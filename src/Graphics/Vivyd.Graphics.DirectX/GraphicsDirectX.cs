using Vivyd.Graphics.DirectX.Textures;
using Vivyd.Graphics.DirectX.Util;

using SharpDX.Direct3D;
using SharpDX.Direct3D11;

namespace Vivyd.Graphics.DirectX;

public partial class GraphicsDirectX : IGraphics
{
    public Device Device { get; }
    public DeviceContext DeviceContext { get; }

    GraphicsPipeline? boundPipeline;
    RenderTargetDirectX? boundRenderTarget;

    public GraphicsDirectX()
    {
        Device = new Device(DriverType.Hardware, DeviceCreationFlags.None);
        DeviceContext = Device.ImmediateContext;
    }

    void CheckRenderTarget()
    {
        if (boundRenderTarget is null)
            throw new InvalidOperationException("No render target is bound to the graphics.");
        if (boundRenderTarget.RenderTargetView.IsDisposed)
            throw new InvalidOperationException("The render target currently bound to the graphics is disposed.");
    }
    void CheckDrawingCapability()
    {
        if (boundPipeline is null)
            throw new InvalidOperationException("No graphics pipeline is bound to the graphics.");
        CheckRenderTarget();
    }

    /// <inheritdoc/>
    public void Draw() => Draw(0);

    /// <inheritdoc/>
    public void Draw(int start)
    {
        CheckDrawingCapability();
        DeviceContext.Draw(boundPipeline!.VertexBuffer!.Size, start);
    }

    /// <inheritdoc/>
    public void Draw(int start, int count)
    {
        CheckDrawingCapability();
        DeviceContext.Draw(count, start);
    }

    void CheckIndexBuffer()
    {
        if (boundPipeline?.IndexBuffer is null)
            throw new InvalidOperationException("No index buffer is bound in the current graphics pipeline.");
    }

    /// <inheritdoc/>
    public void DrawIndexed() => DrawIndexed(0, 0);

    /// <inheritdoc/>
    public void DrawIndexed(int indexStart, int vertexStart)
    {
        CheckDrawingCapability();
        CheckIndexBuffer();
        DeviceContext.DrawIndexed(boundPipeline!.IndexBuffer!.Size, indexStart, vertexStart);
    }

    /// <inheritdoc/>
    public void DrawIndexed(int indexStart, int indexCount, int vertexStart)
    {
        CheckDrawingCapability();
        CheckIndexBuffer();
        DeviceContext.DrawIndexed(indexCount, indexStart, vertexStart);
    }

    /// <inheritdoc/>
    public void Clear(Color color)
    {
        CheckRenderTarget();
        DeviceContext.ClearRenderTargetView(boundRenderTarget!.RenderTargetView, color.ToRawColor());
    }

    /// <inheritdoc/>
    public void SetRenderTarget(IRenderTarget renderTarget)
    {
        if (renderTarget is not RenderTargetDirectX 
            { Width: int width, Height: int height, RenderTargetView: var view } renderTargetDirectX)
            throw new ArgumentException(
                $"The render target of type '{renderTarget.GetType().Name}' is not " +
                $"assignable to the graphics of type '{GetType().Name}'. " +
                $"Expected type is '{nameof(RenderTargetDirectX)}'.",
                nameof(renderTarget));
        
        DeviceContext.Rasterizer.SetViewport(0, 0, width, height);
        DeviceContext.OutputMerger.SetRenderTargets(view);

        boundRenderTarget = renderTargetDirectX;
    }
}