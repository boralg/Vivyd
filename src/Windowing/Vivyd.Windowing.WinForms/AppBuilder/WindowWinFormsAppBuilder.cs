using Vivyd.Graphics.SwapChains;
using Vivyd.Loops;

namespace Vivyd.Windowing.WinForms.AppBuilder;

public static class WindowWinFormsAppBuilder
{
    public static IApp AddScreenWinForms(this IApp app)
    {
        app.Services.Add<IScreen>(new ScreenWinForms());
        return app;
    }

    public static IApp AddWindowWinForms(this IApp app, int width, int height, string title = "App")
    {
        var window = new WindowWinForms(title, width, height, app.Services.Get<ISwapChainSource>());
        app.Services
            .Add<IWindow>(window)
            .Add<IFrameSource>(window);

        app.Closing += window.Close;

        return app;
    }
}