namespace Vivyd.Rendering.SpriteRendering;

/// <summary>
/// Represents a renderer for sprites, batching sprites drawn in the same pass.
/// </summary>
public interface ISpriteRenderer : IRenderer<ISpriteRenderer>
{
    /// <summary>
    /// Draws a sprite texture with the specified transform.
    /// </summary>
    /// <param name="texture">The sprite texture to draw.</param>
    /// <param name="transform">The sprite transform to apply.</param>
    void Draw(ISpriteTexture texture, SpriteTransform transform);

    /// <summary>
    /// Draws a sprite texture with a specified source area and transform.
    /// </summary>
    /// <param name="texture">The sprite texture to draw.</param>
    /// <param name="sourceArea">The source area of the sprite texture to draw.</param>
    /// <param name="transform">The sprite transform to apply.</param>
    void Draw(ISpriteTexture texture, RectangleF sourceArea, SpriteTransform transform);

    /// <summary>
    /// Draws a sprite texture with a specified render area.
    /// </summary>
    /// <param name="texture">The sprite texture to draw.</param>
    /// <param name="renderArea">The render area to draw the sprite texture to.</param>
    void Draw(ISpriteTexture texture, SpriteArea renderArea);

    /// <summary>
    /// Draws a sprite texture with a specified source area and render area.
    /// </summary>
    /// <param name="texture">The sprite texture to draw.</param>
    /// <param name="sourceArea">The source area of the sprite texture to draw.</param>
    /// <param name="renderArea">The render area to draw the sprite texture to.</param>
    void Draw(ISpriteTexture texture, RectangleF sourceArea, SpriteArea renderArea);

    /// <summary>
    /// Draws a sprite texture with a specified transform and material.
    /// </summary>
    /// <param name="texture">The sprite texture to draw.</param>
    /// <param name="transform">The sprite transform to apply.</param>
    /// <param name="material">The sprite material to apply.</param>
    void Draw(ISpriteTexture texture, SpriteTransform transform, ISpriteMaterial material);

    /// <summary>
    /// Draws a sprite texture with a specified source area, transform, and material.
    /// </summary>
    /// <param name="texture">The sprite texture to draw.</param>
    /// <param name="sourceArea">The source area of the sprite texture to draw.</param>
    /// <param name="transform">The sprite transform to apply.</param>
    /// <param name="material">The sprite material to apply.</param>
    void Draw(ISpriteTexture texture, RectangleF sourceArea, SpriteTransform transform, ISpriteMaterial material);

    /// <summary>
    /// Draws a sprite texture with a specified render area and material.
    /// </summary>
    /// <param name="texture">The sprite texture to draw.</param>
    /// <param name="renderArea">The render area to draw the sprite texture to.</param>
    /// <param name="material">The sprite material to apply.</param>
    void Draw(ISpriteTexture texture, SpriteArea renderArea, ISpriteMaterial material);

    /// <summary>
    /// Draws a sprite texture with a specified source area, render area, and material.
    /// </summary>
    /// <param name="texture">The sprite texture to draw.</param>
    /// <param name="sourceArea">The source area of the sprite texture to draw.</param>
    /// <param name="renderArea">The render area to draw the sprite texture to.</param>
    /// <param name="material">The sprite material to apply.</param>
    void Draw(ISpriteTexture texture, RectangleF sourceArea, SpriteArea renderArea, ISpriteMaterial material);
}