using SharpDX.Direct3D11;
using SharpDX.D3DCompiler;

namespace Vivyd.Graphics.DirectX.Shaders;

/// <inheritdoc />
public class VertexShaderDirectX : ShaderDirectX, IVertexShader
{
    public VertexShader VertexShader { get; }
    public ShaderSignature InputSignature { get; }

    public VertexShaderDirectX(Device device, ShaderBytecode bytecode) : base(device)
{
        InputSignature = ShaderSignature.GetInputSignature(bytecode);
        VertexShader = new VertexShader(device, bytecode);
    }

    protected override void ApplyConstantBuffer() =>
        device.ImmediateContext.VertexShader.SetConstantBuffer(0, constantBuffer);

    protected override void ApplyResourceView(ShaderResourceView view, int slot) =>
        device.ImmediateContext.VertexShader.SetShaderResource(slot, view);

    public override void Bind()
    {
        device.ImmediateContext.VertexShader.Set(VertexShader);

        base.Bind();
    }

    public override void Dispose()
    {
        base.Dispose();

        VertexShader.Dispose();
        InputSignature.Dispose();
    }
}