using Vivyd.Graphics;

namespace Vivyd.Rendering.SpriteRendering;

/// <summary>
/// Represents a sprite texture to be drawn with a SpriteRenderer.
/// </summary>
public record SpriteTexture(ITexture Texture, float PixelsPerUnit = 1) : AssetIdRecord, ISpriteTexture
{
    public float PixelsPerUnit { get; set; } = PixelsPerUnit;
}