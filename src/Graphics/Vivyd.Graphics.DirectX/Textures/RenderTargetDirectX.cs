using SharpDX.Direct3D11;

namespace Vivyd.Graphics.DirectX.Textures;

/// <inheritdoc cref="IRenderTarget"/>
public class RenderTargetDirectX : TextureDirectX, IRenderTarget
{
    public RenderTargetView RenderTargetView { get; }

    public RenderTargetDirectX(Device device, Texture2D texture) : base(device, texture)
    {
        RenderTargetView = new(device, texture);
    }

    public RenderTargetDirectX(Device device, TextureDirectX texture) : base(device, texture.Texture)
    {
        RenderTargetView = new(device, texture.Texture);
    }

    public override void Dispose()
    {
        base.Dispose();
        RenderTargetView.Dispose();
    }
}