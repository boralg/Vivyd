using System.Drawing;
using System.Runtime.InteropServices;
using FontStashSharp.Interfaces;
using Vivyd.Graphics;
using Vivyd.Rendering;
using Vivyd.Rendering.SpriteRendering;

namespace Vivyd.TextRendering;

/// <summary>
/// Responsible for managing Font Atlases.
/// </summary>
public class FontAtlasManager : ITexture2DManager
{
    IGraphics graphics;
    ITextureFactory textureFactory;
    SpriteRenderer atlasRenderer;

    public FontAtlasManager(IGraphics graphics, ITextureFactory textureFactory, IGraphicsBufferFactory graphicsBufferFactory, 
        IVertexShader quadBuilder, SpriteMaterial defaultMaterial)
    {
        this.graphics = graphics;
        this.textureFactory = textureFactory;
        atlasRenderer = new(new(Matrix4.Identity, new(), new(), null!), graphics, graphicsBufferFactory, quadBuilder, defaultMaterial);
    }

    /// <summary>
    /// Creates a new FontAtlas with the specified width and height.
    /// </summary>
    /// <param name="width">The width of the FontAtlas.</param>
    /// <param name="height">The height of the FontAtlas.</param>
    /// <returns>A new FontAtlas object.</returns>
    public object CreateTexture(int width, int height)
    {
        var atlas = new FontAtlas(textureFactory.CreateRenderTarget(width, height), 1);

        graphics.SetRenderTarget(atlas.RenderTarget);
        graphics.Clear(new(1f, 1f, 1f, 0f)); // Trick to clear the rendertarget

        return atlas;
    }

    /// <summary>
    /// Gets the size of the texture associated with the provided object.
    /// </summary>
    /// <param name="texture">The object representing the texture to get the size for.</param>
    /// <returns>A Point representing the width and height of the texture.</returns>
    /// <exception cref="ArgumentException">Thrown when the provided object is not a FontAtlas.</exception>
    public Point GetTextureSize(object texture) => texture is FontAtlas { Texture.Width: int width, Texture.Height: int height }
        ? new(width, height)
        : throw new ArgumentException("Object is not a FontAtlas.", nameof(texture));

    /// <summary>
    /// Sets the texture data for the specified FontAtlas.
    /// </summary>
    /// <param name="texture">The FontAtlas to set the texture data for.</param>
    /// <param name="bounds">A System.Drawing.Rectangle representing the bounds of the texture.</param>
    /// <param name="data">The byte array containing the texture data.</param>
    /// <exception cref="ArgumentException">Thrown when the provided object is not a FontAtlas.</exception>
    public void SetTextureData(object texture, System.Drawing.Rectangle bounds, byte[] data)
    {
        if (texture is not FontAtlas fontAtlas) 
            throw new ArgumentException("Object is not a FontAtlas.", nameof(texture));

        var atlas = fontAtlas.RenderTarget;
        atlasRenderer.Pipeline.Transform = Matrix4.OrthoOffCenter(0, atlas.Width, 0, atlas.Height, -1, 1);
        atlasRenderer.Pipeline.RenderTarget = fontAtlas.RenderTarget;

        atlasRenderer.Pipeline = atlasRenderer.Pipeline;

        using ITexture glyphTexture =
                textureFactory.Create(bounds.Width, bounds.Height, MemoryMarshal.Cast<byte, Color>(data));

        atlasRenderer.Pass(DrawToAtlas);

        void DrawToAtlas(ISpriteRenderer atlasRenderer)
        {
            atlasRenderer.Pipeline = atlasRenderer.Pipeline;

            atlasRenderer.Draw(new SpriteTexture(glyphTexture), new SpriteArea
            {
                Target = new(bounds.X, atlas.Height - bounds.Y - bounds.Height, bounds.Width, bounds.Height)
            });
        }
    }
}