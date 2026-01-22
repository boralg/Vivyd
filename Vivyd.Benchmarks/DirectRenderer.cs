using Vivyd.AssetLoaders;
using Vivyd.Graphics;
using Vivyd.Windowing;

namespace Vivyd.Benchmarks;

public abstract class BenchmarkRenderer
{
    public abstract void Draw(List<Circle> circles);
}

public class DirectRenderer : BenchmarkRenderer
{
    IGraphics graphics;
    GraphicsPipeline pipeline;
    Matrix4 proj;

    IWindow window;

    public DirectRenderer(IServiceStore services)
    {
        graphics = services.Get<IGraphics>();

        window = services.Get<IWindow>();

        proj = Matrix4.Ortho(window.Width, window.Height, -1, 1) * Matrix4.Translation(window.Width / 2, window.Height / 2);
        var vertexShader = services.Get<IAssetFileLoader<IVertexShader>>().Load("Assets/texture.vert")!;

        var fragmentShader = services.Get<IAssetFileLoader<IFragmentShader>>().Load("Assets/texture.frag")!;
        fragmentShader.SetTextureSampler(new());

        var verts = new VertexPositionTexcoord[]
        {
            new(new(0, 0), new(0,1)),
            new(new(1, 0), new(1,1)),
            new(new(0, 1), new(0,0)),
            new(new(1, 1), new(1,0)),
            new(new(0, 1), new(0,0)),
            new(new(1, 0), new(1,1)),
        };
        for (var index = 0; index < verts.Length; index++)
        {
            verts[index].position *= 40;
        }

        var quad = services.Get<IGraphicsBufferFactory>().CreateDynamicVertexBuffer<VertexPositionTexcoord>(verts);

        pipeline = new(PrimitiveType.TriangleList, quad, null, vertexShader, new(), fragmentShader, new());
        graphics.SetPipeline(pipeline);
    }

    public override void Draw(List<Circle> circles)
    {
        graphics.SetRenderTarget(window.SwapChain.BackBuffer);
        graphics.Clear(Color.CornflowerBlue);

        foreach (var circle in circles)
        {
            pipeline.VertexShader.SetParameters(proj * Matrix4.Translation(-circle.position));
            pipeline.FragmentShader.SetTexture(circle.texture.Texture);

            graphics.Draw();
        }
    }
}