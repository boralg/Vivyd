using Vivyd.Graphics;
using Vivyd.Rendering.SpriteRendering;

namespace Vivyd.TextRendering;

/// <summary>
/// Represents a Font Atlas, which is a texture containing a collection of glyphs.
/// </summary>
public record FontAtlas(IRenderTarget RenderTarget, float PixelsPerUnit = 100) : AssetIdRecord, ISpriteTexture
{
    /// <summary>
    /// The associated IRenderTarget for this FontAtlas.
    /// </summary>
    public IRenderTarget RenderTarget = RenderTarget;

    public ITexture Texture { get; } = RenderTarget;
    public float PixelsPerUnit { get; set; } = PixelsPerUnit;
}