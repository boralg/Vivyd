using Vivyd.AssetLoaders;
using Vivyd.Graphics;
using Vivyd.Rendering;
using Vivyd.Rendering.SpriteRendering;
using Vivyd.Windowing;

namespace Vivyd.Benchmarks;

public class BatchedRenderer : BenchmarkRenderer
{
    IGraphics graphics;

    ISpriteRenderer renderer;
    IWindow window;

    RendererPipeline pipeline;

    public BatchedRenderer(IServiceStore services)
    {
        graphics = services.Get<IGraphics>();
        window = services.Get<IWindow>();

        renderer = services.Get<ISpriteRenderer>();

        pipeline = new(
            Matrix4.OrthoOffCenter(0, window.Width, 0, window.Height, -1, 1), 
            new(), new(), window.SwapChain.BackBuffer);
    }

    public override void Draw(List<Circle> circles)
    {
        graphics.SetRenderTarget(window.SwapChain.BackBuffer);
        pipeline.RenderTarget = window.SwapChain.BackBuffer;
        renderer.Pipeline = pipeline;

        graphics.Clear(Color.CornflowerBlue);

        foreach (var circle in circles)
        {
            renderer.Draw(circle.texture, new SpriteTransform { Position = circle.position });
        }

        renderer.Display();
    }
}