using Vivyd;
using Vivyd.App;
using Vivyd.Graphics;
using Vivyd.StandardGame.AppBuilder;
using Vivyd.Loops.AppBuilder;
using Vivyd.AssetLoaders;
using Vivyd.Rendering.SpriteRendering;
using Vivyd.Windowing;
using Vivyd.Rendering;

static class Program
{
    static ITexture chess, peppers;
    static IServiceStore services;
    static void Main(string[] args)
    {
        var app = new App().CreateGame(new(800, 400, "Chess"), Backend.DirectX);
        services = app.Services;

        chess = services.Get<IAssetFileLoader<ITexture>>().Load("Assets/chess.jpg");
        peppers = services.Get<IAssetFileLoader<ITexture>>().Load("Assets/peppers.png");

        app.Run(Update, Draw);
    }

    static void Update(Time time)
    {
        services.Get<IGraphics>().SetRenderTarget(services.Get<IWindow>().SwapChain.BackBuffer);
        services.Get<IGraphics>().Clear(Color.Red);

        services.Get<ISpriteRenderer>().Pipeline = new Vivyd.Rendering.RendererPipeline(Matrix4.Identity, new(), new(), services.Get<IWindow>().SwapChain.BackBuffer);

        /*services.Get<ISpriteRenderer>().Draw(new SpriteTexture(chess), new SpriteArea
        {
            Target = new(-1, -1, 2, 2)
        });*/
        services.Get<ISpriteRenderer>().Draw(new SpriteTexture(peppers), new SpriteArea
        {
            Target = new(-1, -1, 1, 2)
        }, services.Get<SpriteMaterials>().Default with { TextureSampler = new(TextureFilterMode.Point) });
        services.Get<ISpriteRenderer>().Draw(new SpriteTexture(peppers), new SpriteArea
        {
            Target = new(0, -1, 1, 2)
        }, services.Get<SpriteMaterials>().Default with { TextureSampler = new(TextureFilterMode.Linear)});

        services.Get<ISpriteRenderer>().Display();

        services.Get<IWindow>().SwapChain.SwapBuffers();
    }

    static void Draw(Time time)
    {

    }
}