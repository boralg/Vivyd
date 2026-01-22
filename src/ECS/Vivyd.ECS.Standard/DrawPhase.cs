using Vivyd.ECS.Standard.Systems;
using Vivyd.ECS.Systems;
using Vivyd.Graphics;
using Vivyd.Rendering;
using Vivyd.Rendering.SpriteRendering;
using Vivyd.Windowing;

namespace Vivyd.ECS.Standard;

/// <summary>
/// A <see cref="Phase{T}"/> to manage all <see cref="DrawSystem"/>s while taking the registered cameras and layers into account during its main sub-phase.
/// </summary>
public class DrawPhase : Phase<DrawSystem>
{
    View cameraDisplayView = ViewEntities.All.With<ViewportBounds, CameraDisplay>().Create();
    View drawableView = ViewEntities.All.With<DrawableComponent, LayerComponent>().Create();

    Dictionary<long, SpriteTexture> renderTargetCache;
    Bag<Bag<Entity>> drawablesByLayer;
    HashSet<IRenderer> activeRenderers;

    /// <summary>
    /// A phase that occurs before the main draw phase.
    /// </summary>
    public Phase<EntitySystem> PreDrawPhase;

    /// <summary>
    /// A phase that occurs after the main draw phase.
    /// </summary>
    public Phase<EntitySystem> PostDrawPhase;

    public DrawPhase(World world) : base(world)
    {
        PreDrawPhase = new(world);
        PostDrawPhase = new(world);

        renderTargetCache = new();
        drawablesByLayer = new();
        activeRenderers = new();
    }

    /// <summary>
    /// Executes the PreDrawPhase, the main phase, and the PostDrawPhase, in this order. The main phase processes all cameras and layers.
    /// </summary>
    public override void Execute()
    {
        PreDrawPhase.Execute();
        DrawCameras();
        PostDrawPhase.Execute();
    }

    void DrawCameras()
    {
        var spriteRenderer = Services.Get<ISpriteRenderer>();
        //var meshRenderer = Services.Get<IMeshRenderer>();
        //var textRenderer = Services.Get<ITextRenderer>();

        var camDisplayEntities = GetEntities(cameraDisplayView);
        var drawableEntities = GetEntities(drawableView);

        var layers = Services.Get<ILayerStack>();

        foreach (var drawablesOnLayer in drawablesByLayer)
            drawablesOnLayer.Clear();

        if (layers.Count > drawablesByLayer.Count)
            for (int i = drawablesByLayer.Count; i < layers.Count; i++)
                drawablesByLayer.Add(new());

        foreach (var drawable in drawableEntities)
            drawablesByLayer[drawable.Get<LayerComponent>().Layer.Index].Add(drawable);

        activeRenderers.Clear();
        foreach (var system in Systems)
            foreach (var activeRenderer in system.ActiveRenderers)
                    activeRenderers.Add(activeRenderer);

        foreach (var camDisplayEntity in camDisplayEntities)
        {
            var display = camDisplayEntity.Get<CameraDisplay>();
            var (camTransform, cam) = display.Camera.Get<Transform, Camera>();

            var displayRenderTarget =
                GetRenderTarget(camDisplayEntity.Id, display.ResolutionWidth, display.ResolutionHeight);

            var graphics = Services.Get<IGraphics>();
            graphics.SetRenderTarget((IRenderTarget)displayRenderTarget.Texture);

            var clearColor = camDisplayEntity.Query<ClearColor>();
            if (clearColor is not null) graphics.Clear(clearColor.Color);

            foreach (var activeRenderer in activeRenderers)
                activeRenderer.Pipeline = UpdatePipeline(activeRenderer.Pipeline, cam, camTransform, (IRenderTarget)displayRenderTarget.Texture);

            foreach (var layer in layers)
            {
                if (!cam.VisibleLayers.Contains(layer)) continue;

                foreach (var system in Systems)
                {
                    system.Execute(new(drawablesByLayer[layer.Index]));
                }

                foreach (var activeRenderer in activeRenderers)
                    activeRenderer.Display();
            }
        }

        var window = Services.Get<IWindow>();

        spriteRenderer.Pipeline = UpdatePipeline(spriteRenderer.Pipeline, window.SwapChain.BackBuffer);
        //meshRenderer.Pipeline = UpdatePipeline(meshRenderer.Pipeline, window.SwapChain.BackBuffer);
        //textRenderer.Pipeline = UpdatePipeline(textRenderer.Pipeline, window.SwapChain.BackBuffer);

        foreach (var camDisplayEntity in camDisplayEntities)
        {
            var (bounds, display) = camDisplayEntity.Get<ViewportBounds, CameraDisplay>();

            spriteRenderer.Draw(
                GetRenderTarget(camDisplayEntity.Id, display.ResolutionWidth, display.ResolutionHeight),
                new SpriteArea
                {
                    Target = bounds.Rectangle
                });

            spriteRenderer.Display();
        }
    }

    RendererPipeline UpdatePipeline(RendererPipeline rendererPipeline, Camera cam, Transform camTransform, IRenderTarget renderTarget)
    {
        rendererPipeline.RenderTarget = renderTarget;
        rendererPipeline.Transform =
            Matrix4.Ortho(cam.Width, cam.Height, -1, 1) *
            Matrix4.RotationZ(-camTransform.Rotation) * 
            Matrix4.Translation(-camTransform.Position) *
            Matrix4.Scaling(camTransform.Scale);

        return rendererPipeline;
    }
    RendererPipeline UpdatePipeline(RendererPipeline rendererPipeline, IRenderTarget renderTarget)
    {
        rendererPipeline.RenderTarget = renderTarget;
        rendererPipeline.Transform = Matrix4.OrthoOffCenter(0, 1, 0, 1, -1, 1);

        return rendererPipeline;
    }

    SpriteTexture GetRenderTarget(long entityId, int width, int height)
    {
        if (renderTargetCache.TryGetValue(entityId, out var renderTarget))
        {
            if (renderTarget.Texture.Width == width && renderTarget.Texture.Height == height) return renderTarget;
            renderTarget.Texture.Dispose();
            renderTargetCache.Remove(entityId);
        }

        var newRenderTarget = Services.Get<ITextureFactory>().CreateRenderTarget(width, height);
        
        renderTargetCache.Add(entityId, new(newRenderTarget));

        return new SpriteTexture(newRenderTarget);
    }
}