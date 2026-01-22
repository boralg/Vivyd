using SharpDX.Direct3D;
using SharpDX.Direct3D11;
using Vivyd.Graphics.DirectX.Buffers;
using Vivyd.Graphics.DirectX.Shaders;
using Vivyd.Graphics.DirectX.Util;
using D3D11 = SharpDX.Direct3D11;

namespace Vivyd.Graphics.DirectX;

public partial class GraphicsDirectX
{
    Blending? currentBlending;
    Color? currentBlendConstant;

    Rectangle? currentScissorRectangle;

    bool isDepthStencilSet;

    /// <inheritdoc/>
    public void SetPipeline(GraphicsPipeline pipeline)
    {
        SetPrimitiveType(pipeline.PrimitiveType);
        SetVertexShader(pipeline.VertexShader);
        SetFragmentShader(pipeline.FragmentShader);
        SetVertexBuffer(pipeline.VertexBuffer, (VertexShaderDirectX)pipeline.VertexShader);
        if (pipeline.IndexBuffer is not null) SetIndexBuffer(pipeline.IndexBuffer);
        SetRasterizer(pipeline.Rasterizer);
        SetBlending(pipeline.Blending);
        SetDepthStencil();

        boundPipeline = pipeline;
    }

    void SetPrimitiveType(PrimitiveType primitiveType)
    {
        if (boundPipeline?.PrimitiveType == primitiveType) return;

        DeviceContext.InputAssembler.PrimitiveTopology = primitiveType switch
        {
            PrimitiveType.PointList => PrimitiveTopology.PointList,
            PrimitiveType.LineList => PrimitiveTopology.LineList,
            PrimitiveType.LineStrip => PrimitiveTopology.LineStrip,
            PrimitiveType.TriangleList => PrimitiveTopology.TriangleList,
            PrimitiveType.TriangeStrip => PrimitiveTopology.TriangleStrip,
            _ => throw new ArgumentOutOfRangeException(nameof(primitiveType), primitiveType, null)
        };
    }

    void SetVertexBuffer(IVertexBuffer? vertexBuffer, VertexShaderDirectX boundVertexShader)
    {
        if (boundPipeline?.VertexBuffer == vertexBuffer) return;

        if (vertexBuffer is null)
        {
            DeviceContext.InputAssembler.InputLayout = new((nint)0);
            DeviceContext.InputAssembler.SetVertexBuffers(0, new VertexBufferBinding(null, 0, 0));
            return;
        }

        if (vertexBuffer is not GraphicsBufferDirectX vertexBufferDirectX)
            throw new ArgumentException(
                $"The vertex buffer of type '{vertexBuffer.GetType().Name}' is not assignable to the graphics of type '{GetType().Name}'." +
                $" Expected type is '{typeof(VertexBufferDirectX<>).Name}'.",
                nameof(vertexBuffer));

        DeviceContext.InputAssembler.InputLayout =
            new(Device, boundVertexShader.InputSignature, ((IVertexBufferDirectX)vertexBufferDirectX).InputElements);

        DeviceContext.InputAssembler.SetVertexBuffers(0,
            new VertexBufferBinding(vertexBufferDirectX.Buffer, vertexBufferDirectX.ElementSize, 0));
    }

    void SetIndexBuffer(IIndexBuffer indexBuffer)
    {
        if (boundPipeline?.IndexBuffer == indexBuffer) return;

        if (indexBuffer is not GraphicsBufferDirectX indexBufferDirectX)
            throw new ArgumentException(
                $"The index buffer of type '{indexBuffer.GetType().Name}' is not assignable to the graphics of type '{GetType().Name}'." +
                $" Expected type is '{typeof(IndexBufferDirectX<>).Name}'.",
                nameof(indexBuffer));

        DeviceContext.InputAssembler.SetIndexBuffer(indexBufferDirectX.Buffer, ((IIndexBufferDirectX)indexBufferDirectX).GetFormat(), 0);
    }

    void SetVertexShader(IVertexShader vertexShader)
    {
        if (boundPipeline?.VertexShader == vertexShader) return;

        if (vertexShader is not VertexShaderDirectX vertexShaderDirectX)
            throw new ArgumentException(
                $"The vertex shader of type '{vertexShader.GetType().Name}' is not assignable to the graphics of type '{GetType().Name}'." +
                $" Expected type is '{nameof(VertexShaderDirectX)}'.",
                nameof(vertexShader));

        ((VertexShaderDirectX?)boundPipeline?.VertexShader)?.Unbind();
        vertexShaderDirectX.Bind();
    }

    void SetFragmentShader(IFragmentShader fragmentShader)
    {
        if (boundPipeline?.FragmentShader == fragmentShader) return;

        if (fragmentShader is not FragmentShaderDirectX fragmentShaderDirectX)
            throw new ArgumentException(
                $"The fragment shader of type '{fragmentShader.GetType().Name}' is not assignable to the graphics of type '{GetType().Name}'." +
                $" Expected type is '{nameof(FragmentShaderDirectX)}'.",
                nameof(fragmentShader));

        ((FragmentShaderDirectX?)boundPipeline?.FragmentShader)?.Unbind();
        fragmentShaderDirectX.Bind();
    }

    void SetRasterizer(Rasterizer rasterizer)
    {
        if (boundPipeline?.Rasterizer == rasterizer && 
            rasterizer.ScissorRectangle == currentScissorRectangle) 
            return;

        RasterizerStateDescription rsd = new RasterizerStateDescription
        {
            CullMode = GetCullMode(rasterizer.CullMode),
            DepthBias = 0,
            DepthBiasClamp = 0,
            FillMode = GetFillMode(rasterizer.FillMode),
            IsAntialiasedLineEnabled = true,
            IsDepthClipEnabled = true,
            IsFrontCounterClockwise = rasterizer.IsFrontCounterClockwise,
            IsMultisampleEnabled = true,
            IsScissorEnabled = rasterizer.ScissorRectangle is not null,
            SlopeScaledDepthBias = 0,
        };

        DeviceContext.Rasterizer.State = new RasterizerState(Device, rsd);

        if (rasterizer.ScissorRectangle is { Top: int top, Bottom: int bottom, Left: int left, Right: int right })
            DeviceContext.Rasterizer.SetScissorRectangle(left, top, right, bottom);

        currentScissorRectangle = rasterizer.ScissorRectangle;

        return;

        D3D11.CullMode GetCullMode(CullMode cullMode) => cullMode switch
        {
            CullMode.None => D3D11.CullMode.None,
            CullMode.Front => D3D11.CullMode.Front,
            CullMode.Back => D3D11.CullMode.Back,
            _ => throw new ArgumentOutOfRangeException(nameof(cullMode), cullMode, null)
        };
        D3D11.FillMode GetFillMode(FillMode fillMode) => fillMode switch
        {
            FillMode.Solid => D3D11.FillMode.Solid,
            FillMode.Wireframe => D3D11.FillMode.Wireframe,
            _ => throw new ArgumentOutOfRangeException(nameof(fillMode), fillMode, null)
        };
    }

    void SetBlending(Blending? blending)
    {
        if (currentBlending == blending && 
            (blending is null || blending.BlendConstant == currentBlendConstant))
            return;

        BlendStateDescription bsd = new BlendStateDescription
        {
            AlphaToCoverageEnable = false,
        };

        bsd.RenderTarget[0].IsBlendEnabled = blending is not null;
        bsd.RenderTarget[0].RenderTargetWriteMask = ColorWriteMaskFlags.All;

        if (blending is null)
        {
            DeviceContext.OutputMerger.BlendState = new BlendState(Device, bsd);

            currentBlending = blending;
            return;
        }

        bsd.RenderTarget[0].SourceBlend = GetBlendOption(blending.SourceColorFactor);
        bsd.RenderTarget[0].DestinationBlend = GetBlendOption(blending.DestinationColorFactor);
        bsd.RenderTarget[0].BlendOperation = GetBlendOperation(blending.ColorOperation);

        bsd.RenderTarget[0].SourceAlphaBlend = GetBlendOption(blending.SourceAlphaFactor);
        bsd.RenderTarget[0].DestinationAlphaBlend = GetBlendOption(blending.DestinationAlphaFactor);
        bsd.RenderTarget[0].AlphaBlendOperation = GetBlendOperation(blending.AlphaOperation);

        if (blending.BlendConstant is { } blendConstant)
            DeviceContext.OutputMerger.BlendFactor = blendConstant.ToRawColor();

        DeviceContext.OutputMerger.BlendState = new BlendState(Device, bsd);

        currentBlending = blending;
        currentBlendConstant = blending.BlendConstant;

        return;

        BlendOption GetBlendOption(BlendFactor blendFactor) => blendFactor switch
        {
            BlendFactor.Zero => BlendOption.Zero,
            BlendFactor.One => BlendOption.One,
            BlendFactor.SourceColor => BlendOption.SourceColor,
            BlendFactor.InverseSourceColor => BlendOption.InverseSourceColor,
            BlendFactor.SourceAlpha => BlendOption.SourceAlpha,
            BlendFactor.InverseSourceAlpha => BlendOption.InverseSourceAlpha,
            BlendFactor.DestinationColor => BlendOption.DestinationAlpha,
            BlendFactor.InverseDestinationColor => BlendOption.InverseDestinationColor,
            BlendFactor.DestinationAlpha => BlendOption.DestinationAlpha,
            BlendFactor.InverseDestinationAlpha => BlendOption.InverseDestinationAlpha,
            BlendFactor.Constant => BlendOption.BlendFactor,
            BlendFactor.InverseConstant => BlendOption.InverseBlendFactor,
            _ => throw new ArgumentOutOfRangeException(nameof(blendFactor), blendFactor, null)
        };
        D3D11.BlendOperation GetBlendOperation(BlendOperation blendOperation) => blendOperation switch
        {
            BlendOperation.Add => D3D11.BlendOperation.Add,
            BlendOperation.Subtract => D3D11.BlendOperation.Subtract,
            BlendOperation.ReverseSubtract => D3D11.BlendOperation.ReverseSubtract,
            BlendOperation.Min => D3D11.BlendOperation.Minimum,
            BlendOperation.Max => D3D11.BlendOperation.Maximum,
            _ => throw new ArgumentOutOfRangeException(nameof(blendOperation), blendOperation, null)
        };
    }

    void SetDepthStencil()
    {
        if (isDepthStencilSet) return;

        DepthStencilStateDescription dssd = new DepthStencilStateDescription
        {
            IsDepthEnabled = false,
            DepthComparison = Comparison.Always,
            DepthWriteMask = DepthWriteMask.Zero,
        };

        DeviceContext.OutputMerger.DepthStencilState = new DepthStencilState(Device, dssd);

        isDepthStencilSet = true;
    }
}