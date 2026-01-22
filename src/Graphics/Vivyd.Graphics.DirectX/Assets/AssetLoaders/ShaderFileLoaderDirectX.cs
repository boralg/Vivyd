using SharpDX.D3DCompiler;
using SharpDX.Direct3D11;
using Vivyd.Assets.AssetLoaders;

namespace Vivyd.Graphics.DirectX.Assets.AssetLoaders;

/// <summary>
/// Represents base class for shader file loaders for DirectX.
/// </summary>
public abstract class ShaderFileLoaderDirectX<T> : AssetFileLoader<T> where T : class, IShader
{
    protected abstract string ProfileName { get; }

    protected Device Device { get; }

    protected ShaderFileLoaderDirectX(Device device)
    {
        Device = device;
    }

    public override T Load(string path)
    {
        using var byteCode = ShaderBytecode.CompileFromFile(path, "main", ProfileName);
        return LoadFromBytecode(byteCode);
    }

    protected abstract T LoadFromBytecode(ShaderBytecode bytecode);
}