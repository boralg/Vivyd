using Vivyd.Windowing;

namespace Vivyd.Inputs.DirectX.AppBuilder;

public static class InputDirectXAppBuilder
{
    public static IApp AddInputDirectX(this IApp app)
    {
        app.Services.Add<IInput>(new InputDirectX(app.Services.Get<IWindow>()));
        return app;
    }
}