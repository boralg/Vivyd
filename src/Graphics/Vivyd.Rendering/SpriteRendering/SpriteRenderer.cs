using Vivyd.Graphics;

namespace Vivyd.Rendering.SpriteRendering;

/// <inheritdoc/>
public partial class SpriteRenderer : Renderer<ISpriteRenderer>, ISpriteRenderer
{
    protected SpriteBatcher spriteBatcher;
    SpriteMaterial defaultMaterial;

    public SpriteRenderer(RendererPipeline pipeline,
        IGraphics graphics,
        IGraphicsBufferFactory graphicsBufferFactory,
        IVertexShader quadBuilder,
        SpriteMaterial defaultMaterial) : base(pipeline)
    {
        spriteBatcher = new(graphics, new(
            PrimitiveType.TriangleList,
            null,
            null,
            quadBuilder,
            pipeline.Rasterizer,
            null!,
            pipeline.Blending
            ), graphicsBufferFactory,
            defaultMaterial);

        this.defaultMaterial = defaultMaterial;
    }

    protected override void SetTransform(in Matrix4 transform)
    {
        spriteBatcher.SetTransform(transform);
    }
    protected override void SetRenderTarget(IRenderTarget renderTarget)
    {
        spriteBatcher.SetRenderTarget(renderTarget);
    }
    protected override void SetPipelineState(RendererPipeline pipeline)
    {
        spriteBatcher.SetPipelineState(pipeline);
    }

    public override void Display()
    {
        spriteBatcher.Draw();
    }

    public override void Pass(Action<ISpriteRenderer> drawAction)
    {
        // End any potentially ongoing pass
        Display();

        drawAction(this);

        // End this pass
        Display();
    }

    public void Draw(ISpriteTexture texture, SpriteTransform transform)
    {
        spriteBatcher.Add(new(texture, defaultMaterial), new(transform, texture.Texture));
    }
    public void Draw(ISpriteTexture texture, RectangleF sourceArea, SpriteTransform transform)
    {
        spriteBatcher.Add(new(texture, defaultMaterial), new(transform, sourceArea));
    }
    public void Draw(ISpriteTexture texture, SpriteArea renderArea)
    {
        spriteBatcher.Add(new(texture, defaultMaterial), new(renderArea, texture.Texture));
    }
    public void Draw(ISpriteTexture texture, RectangleF sourceArea, SpriteArea renderArea)
    {
        spriteBatcher.Add(new(texture, defaultMaterial), new(renderArea, sourceArea));
    }
    public void Draw(ISpriteTexture texture, SpriteTransform transform, ISpriteMaterial material)
    {
        spriteBatcher.Add(new(texture, material), new(transform, texture.Texture));
    }
    public void Draw(ISpriteTexture texture, RectangleF sourceArea, SpriteTransform transform, ISpriteMaterial material)
    {
        spriteBatcher.Add(new(texture, material), new(transform, sourceArea));
    }
    public void Draw(ISpriteTexture texture, SpriteArea renderArea, ISpriteMaterial material)
    {
        spriteBatcher.Add(new(texture, material), new(renderArea, texture.Texture));
    }
    public void Draw(ISpriteTexture texture, RectangleF sourceArea, SpriteArea renderArea, ISpriteMaterial material)
    {
        spriteBatcher.Add(new(texture, material), new(renderArea, sourceArea));
    }
}