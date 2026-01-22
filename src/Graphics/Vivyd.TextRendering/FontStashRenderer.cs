using FontStashSharp.Interfaces;
using Vivyd.Graphics;
using Vivyd.Rendering;
using Vivyd.Rendering.SpriteRendering;

namespace Vivyd.TextRendering;

/// <summary>
/// Renders text using a FontStash implementation.
/// </summary>
public class FontStashRenderer : IFontStashRenderer
{
    SpriteRenderer spriteRenderer;

    /// <summary>
    /// The RendererPipeline for this FontStashRenderer.
    /// </summary>
    public RendererPipeline Pipeline
    {
        get => spriteRenderer.Pipeline;
        set => spriteRenderer.Pipeline = value;
    }

    /// <summary>
    /// The current line height for the text.
    /// </summary>
    public int CurrentLineHeight { get; set; }

    /// <summary>
    /// Gets or sets the current transformation matrix for the text.
    /// </summary>
    public Matrix4 CurrentTransform
    {
        get => spriteRenderer.Pipeline.Transform;
        set
        {
            spriteRenderer.Pipeline.Transform = value;
            spriteRenderer.Pipeline = spriteRenderer.Pipeline;
        }
    }

    /// <summary>
    /// The current SpriteMaterial for the text glyphs.
    /// </summary>
    public ISpriteMaterial? CurrentMaterial { get; set; }

    public FontStashRenderer(IGraphics graphics, ITextureFactory textureFactory,
        IGraphicsBufferFactory graphicsBufferFactory,
        IVertexShader textQuadBuilder, IVertexShader atlasQuadBuilder, SpriteMaterial defaultMaterial)
    {
        spriteRenderer = new(new RendererPipeline(Matrix4.Identity, new(), new(), null!), graphics,
            graphicsBufferFactory, textQuadBuilder, defaultMaterial);

        TextureManager = new FontAtlasManager(graphics, textureFactory, graphicsBufferFactory,
            atlasQuadBuilder, defaultMaterial);
    }

    /// <summary>
    /// Draws the specified texture using the provided parameters.
    /// </summary>
    /// <param name="texture">The texture to draw.</param>
    /// <param name="pos">The position to draw the texture at.</param>
    /// <param name="src">The source rectangle defining the portion of the texture to draw.</param>
    /// <param name="color">The color to apply to the texture.</param>
    /// <param name="rotation">The rotation to apply to the texture.</param>
    /// <param name="scale">The scale to apply to the texture.</param>
    /// <param name="depth">The depth to draw the texture at.</param>
    /// <exception cref="ArgumentException">Thrown when the provided object is not a FontAtlas.</exception>
    public void Draw(object texture, System.Numerics.Vector2 pos, System.Drawing.Rectangle? src, System.Drawing.Color color, float rotation, System.Numerics.Vector2 scale, float depth)
    {
        if (texture is not FontAtlas atlas)
            throw new ArgumentException("Object is not a FontAtlas.", nameof(texture));
        if (src is not { X: int x, Y: int y, Width: int width, Height: int height })
            return;

        spriteRenderer.Draw(atlas, new(x, y, width, height), new SpriteTransform
        {
            Position = new(pos.X, CurrentLineHeight - pos.Y - height), // coordinate transformation (the internal font system works with MonoGame-like coordinate system)
        }, CurrentMaterial!);
    }

    /// <summary>
    /// The ITexture2DManager used by this FontStashRenderer.
    /// </summary>
    public ITexture2DManager TextureManager { get; }
}