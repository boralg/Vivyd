using SharpDX.D3DCompiler;
using SharpDX.Direct3D11;
using Vivyd.Graphics.DirectX.Shaders;

namespace Vivyd.Graphics.DirectX.Assets.AssetLoaders;

/// <summary>
/// Represents a shader file loader for DirectX that loads fragment shaders.
/// </summary>
public class FragmentShaderFileLoaderDirectX : ShaderFileLoaderDirectX<IFragmentShader>
{
    protected override string ProfileName => "ps_5_0";

    public FragmentShaderFileLoaderDirectX(Device device) : base(device)
    { }

    protected override FragmentShaderDirectX LoadFromBytecode(ShaderBytecode bytecode) => new(Device, bytecode);
}