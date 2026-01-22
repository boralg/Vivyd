using Vivyd.Graphics;
using Vivyd.Rendering;
using Vivyd.Rendering.SpriteRendering;

namespace Vivyd.TextRendering;

/// <inheritdoc cref="ITextRenderer"/>
public class TextRenderer : ITextRenderer
{
    FontStashRenderer fontStashRenderer;
    public RendererPipeline Pipeline
    {
        get => fontStashRenderer.Pipeline;
        set => fontStashRenderer.Pipeline = value;
    }

    SpriteMaterial defaultMaterial;

    public void Display()
    {
        // End the internal SpriteRenderer's pass by calling the Pipeline's setter
        Pipeline = Pipeline;
    }

    public TextRenderer(IGraphics graphics, ITextureFactory textureFactory,
        IGraphicsBufferFactory graphicsBufferFactory,
        IVertexShader textQuadBuilder, IVertexShader atlasQuadBuilder, SpriteMaterial defaultMaterial)
    {
        this.defaultMaterial = defaultMaterial;
        fontStashRenderer = new(graphics, textureFactory, graphicsBufferFactory, textQuadBuilder, atlasQuadBuilder, defaultMaterial);
    }

    public void Pass(Action<ITextRenderer> drawAction)
    {
        Display();

        drawAction(this);

        Display();
    }

    public void Draw(ISizedFont sizedFont, string text, SpriteTransform transform)
    {
        var font = ((SizedFont)sizedFont);

        fontStashRenderer.CurrentLineHeight = font.LineHeight;

        var prevTransform = fontStashRenderer.CurrentTransform;
        fontStashRenderer.CurrentTransform = prevTransform * Matrix4.Translation(transform.Pivot + transform.Position)
                                                           * Matrix4.Scaling(new Vector3(transform.Scale, 1))
                                                           * Matrix4.RotationZ(transform.Rotation)
                                                           * Matrix4.Translation(-transform.Pivot);
        
        fontStashRenderer.CurrentMaterial = defaultMaterial;

        font.DrawText(fontStashRenderer, text, Vector2.Zero);

        fontStashRenderer.CurrentTransform = prevTransform;
    }

    public void Draw(ISizedFont sizedFont, string text, SpriteTransform transform, ISpriteMaterial material)
    {
        var font = ((SizedFont)sizedFont);
        fontStashRenderer.CurrentLineHeight = font.LineHeight;

        var prevTransform = fontStashRenderer.CurrentTransform;
        fontStashRenderer.CurrentTransform = prevTransform * Matrix4.Translation(transform.Pivot + transform.Position)
                                                           * Matrix4.Scaling(new Vector3(transform.Scale, 1))
                                                           * Matrix4.RotationZ(transform.Rotation)
                                                           * Matrix4.Translation(-transform.Pivot);

        fontStashRenderer.CurrentMaterial = material;

        font.DrawText(fontStashRenderer, text, Vector2.Zero);

        fontStashRenderer.CurrentTransform = prevTransform;
    }
}