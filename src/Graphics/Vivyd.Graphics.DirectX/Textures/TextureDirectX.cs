using SharpDX.Direct3D11;

namespace Vivyd.Graphics.DirectX.Textures;

/// <inheritdoc cref="ITexture"/>
public class TextureDirectX : ITexture
{
    public int Id { get; } = IAssetId.GetInt();

    public Texture2D Texture { get; }
    public ShaderResourceView? View { get; }

    public TextureDirectX(Device device, Texture2D texture)
    {
        Texture = texture;
        if (texture.Description.BindFlags.HasFlag(BindFlags.ShaderResource))
            View = new(device, texture);

        Width = texture.Description.Width;
        Height = texture.Description.Height;
    }

    public int Width { get; }
    public int Height { get; }

    public virtual void Dispose()
    {
        Texture.Dispose();
        View?.Dispose();
    }
}