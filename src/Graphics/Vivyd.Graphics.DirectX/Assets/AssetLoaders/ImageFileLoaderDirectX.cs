using SharpDX;
using SharpDX.Direct3D11;
using SharpDX.DXGI;
using SharpDX.WIC;
using Vivyd.Graphics.DirectX.Textures;
using Device = SharpDX.Direct3D11.Device;
using PixelFormat = SharpDX.WIC.PixelFormat;

namespace Vivyd.Graphics.DirectX.Assets.AssetLoaders;

/// <summary>
/// Represents a texture file loader for DirectX that loads images.
/// </summary>
public class ImageFileLoaderDirectX : TextureFileLoaderDirectX
{
    public ImageFileLoaderDirectX(Device device) : base(device)
    { }

    public override TextureDirectX Load(string path) => new(Device, CreateTexture2DFromBitmap(LoadBitmap(path)));

    BitmapSource LoadBitmap(string filename)
    {
        var bitmapDecoder = new BitmapDecoder(
            Factory,
            filename,
            DecodeOptions.CacheOnDemand
        );

        var formatConverter = new FormatConverter(Factory);

        formatConverter.Initialize(
            bitmapDecoder.GetFrame(0),
            PixelFormat.Format32bppPRGBA,
            BitmapDitherType.None,
            null,
            0.0, 
            BitmapPaletteType.Custom
        );

        return formatConverter;
    }

    Texture2D CreateTexture2DFromBitmap(BitmapSource bitmapSource)
    {
        int stride = bitmapSource.Size.Width * 4;

        using var buffer = new DataStream(bitmapSource.Size.Height * stride, true, true);
        bitmapSource.CopyPixels(stride, buffer);

        return new Texture2D(Device, new Texture2DDescription
        {
            Width = bitmapSource.Size.Width,
            Height = bitmapSource.Size.Height,
            ArraySize = 1,
            BindFlags = BindFlags.ShaderResource,
            Usage = ResourceUsage.Immutable,
            CpuAccessFlags = CpuAccessFlags.None,
            Format = Format.R8G8B8A8_UNorm,
            MipLevels = 1,
            OptionFlags = ResourceOptionFlags.None,
            SampleDescription = new SampleDescription(1, 0),
        }, new DataRectangle(buffer.DataPointer, stride));
    }
}