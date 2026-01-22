using Vivyd.Graphics;

namespace Vivyd.Rendering.SpriteRendering;

/// <summary>
/// Represents a sprite texture to be drawn with a SpriteRenderer.
/// </summary>
public interface ISpriteTexture : IAssetId<int>
{
    /// <summary>
    /// The underlying texture data of the sprite texture.
    /// </summary>
    ITexture Texture { get; }

    /// <summary>
    /// The width of the sprite texture in pixels.
    /// </summary>
    int Width => Texture.Width;

    /// <summary>
    /// The height of the sprite texture in pixels.
    /// </summary>
    int Height => Texture.Height;

    /// <summary>
    /// The number of pixels per world unit for the sprite texture.
    /// </summary>
    float PixelsPerUnit { get; set; }
}