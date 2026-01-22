using Vivyd.Graphics.SwapChains;
using Vivyd.Loops;

namespace Vivyd.Windowing.Silk.AppBuilder;

public static class WindowSilkAppBuilder
{
    public static IApp AddWindowSilk(this IApp app, int width, int height, string title = "App")
    {
        var window = new WindowSilk(title, width, height, app.Services.Get<ISwapChainSource>());
        app.Services
            .Add<IWindow>(window)
            .Add<IFrameSource>(window);

        app.Closing += window.Close;

        return app;
    }
}