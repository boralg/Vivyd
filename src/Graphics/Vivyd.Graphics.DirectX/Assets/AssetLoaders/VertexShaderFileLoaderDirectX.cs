using SharpDX.D3DCompiler;
using SharpDX.Direct3D11;
using Vivyd.Graphics.DirectX.Shaders;

namespace Vivyd.Graphics.DirectX.Assets.AssetLoaders;

/// <summary>
/// Represents shader file loader for DirectX that loads vertex shaders.
/// </summary>
public class VertexShaderFileLoaderDirectX : ShaderFileLoaderDirectX<IVertexShader>
{
    protected override string ProfileName => "vs_5_0";

    public VertexShaderFileLoaderDirectX(Device device) : base(device)
    { }

    protected override VertexShaderDirectX LoadFromBytecode(ShaderBytecode bytecode) => new(Device, bytecode);
}