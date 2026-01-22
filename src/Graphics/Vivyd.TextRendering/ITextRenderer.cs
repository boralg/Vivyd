using Vivyd.Rendering;
using Vivyd.Rendering.SpriteRendering;

namespace Vivyd.TextRendering;

/// <summary>
/// Represents a renderer for text, batching characters of a string drawn in the same pass.
/// </summary>
public interface ITextRenderer : IRenderer<ITextRenderer>
{
    /// <summary>
    /// Draws text using the specified sized font, text, and transform.
    /// </summary>
    /// <param name="sizedFont">The font to use for rendering the text.</param>
    /// <param name="text">The text to render.</param>
    /// <param name="transform">The transformation to apply to the text.</param>
    void Draw(ISizedFont sizedFont, string text, SpriteTransform transform);

    /// <summary>
    /// Draws text using the specified sized font, text, transform, and material.
    /// </summary>
    /// <param name="sizedFont">The font to use for rendering the text.</param>
    /// <param name="text">The text to render.</param>
    /// <param name="transform">The transformation to apply to the text.</param>
    /// <param name="material">The material to apply to the text.</param>
    void Draw(ISizedFont sizedFont, string text, SpriteTransform transform, ISpriteMaterial material);
}