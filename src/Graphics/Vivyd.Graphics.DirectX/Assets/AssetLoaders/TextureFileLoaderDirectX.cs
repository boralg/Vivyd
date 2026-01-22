using SharpDX.Direct3D11;
using SharpDX.WIC;
using Vivyd.Assets.AssetLoaders;

namespace Vivyd.Graphics.DirectX.Assets.AssetLoaders;

/// <summary>
/// Represents a base class for texture file loaders for DirectX.
/// </summary>
public abstract class TextureFileLoaderDirectX : AssetFileLoader<ITexture>
{
    protected Device Device { get; }
    protected ImagingFactory2 Factory { get; }

    protected TextureFileLoaderDirectX(Device device)
    {
        Device = device;
        Factory = new();
    }
}