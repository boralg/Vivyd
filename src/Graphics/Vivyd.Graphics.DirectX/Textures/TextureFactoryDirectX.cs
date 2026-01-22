using SharpDX;
using SharpDX.Direct3D11;
using SharpDX.DXGI;
using D3D11 = SharpDX.Direct3D11;

namespace Vivyd.Graphics.DirectX.Textures;

/// <inheritdoc cref="ITextureFactory"/>
public class TextureFactoryDirectX : ITextureFactory
{
    protected D3D11.Device Device { get; }

    public TextureFactoryDirectX(D3D11.Device device)
    {
        Device = device;
    }

    /// <summary>
    /// Creates an empty texture with the specified width and height.
    /// </summary>
    public ITexture Create(int width, int height) =>
        new TextureDirectX(Device, new(Device, GetDescription(width, height, TextureFlags.Sampled)));

    public unsafe ITexture Create(int width, int height, ReadOnlySpan<Color> data)
    {
        fixed (Color* ptr = data)
            return new TextureDirectX(Device,
                new(Device, GetDescription(width, height, TextureFlags.Sampled),
                    new DataRectangle((nint)ptr, 4 * width)));
    }

    public unsafe ITexture Create(Color[,] data)
    {
        int width = data.GetLength(1), height = data.GetLength(0);

        fixed (Color* ptr = data)
            return new TextureDirectX(Device,
                new(Device, GetDescription(width, height, TextureFlags.Sampled),
                    new DataRectangle((nint)ptr, 4 * width)));
    }

    public IRenderTarget CreateRenderTarget(int width, int height)
    {
        if (width <= 0 || height <= 0)
        {
            width = 16;
            height = 16;
        }

        return new RenderTargetDirectX(Device,
            new TextureDirectX(Device,
                new(Device, GetDescription(width, height, TextureFlags.Sampled | TextureFlags.RenderTarget))));
    }

    Texture2DDescription GetDescription(int width, int height, TextureFlags textureFlags)
    {
        var desc = new Texture2DDescription
        {
            Width = width,
            Height = height,
            ArraySize = 1,
            BindFlags = BindFlags.None,
            Usage = ResourceUsage.Default,
            CpuAccessFlags = CpuAccessFlags.None,
            Format = Format.R8G8B8A8_UNorm,
            MipLevels = 1,
            OptionFlags = ResourceOptionFlags.None,
            SampleDescription = new SampleDescription(1, 0),
        };

        if (textureFlags.HasFlag(TextureFlags.Sampled)) desc.BindFlags |= BindFlags.ShaderResource;
        if (textureFlags.HasFlag(TextureFlags.RenderTarget)) desc.BindFlags |= BindFlags.RenderTarget;
        //if (textureFlags.HasFlag(TextureFlags.Read)) desc.CpuAccessFlags |= D3D11.CpuAccessFlags.Read;
        //if (textureFlags.HasFlag(TextureFlags.Write)) desc.CpuAccessFlags |= D3D11.CpuAccessFlags.Write;
        //if (textureFlags.HasFlag(TextureFlags.Shared)) desc.OptionFlags |= D3D11.ResourceOptionFlags.Shared;

        return desc;
    }
}