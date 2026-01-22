using Vivyd.Inputs.DirectX;
using Vivyd.Inputs.DirectX.AppBuilder;

namespace Vivyd.Inputs.Keyboards.DirectX.AppBuilder;

public static class KeyboardDirectXAppBuilder
{
    static IApp AddRawKeyboardDirectX(this IApp app, bool addToInput)
    {
        if (!app.Services.Has<IInput>())
            app.AddInputDirectX();

        var keyboard = new RawKeyboardDirectX((InputDirectX)app.Services.Get<IInput>());

        app.Services.Add<IRawKeyboard>(keyboard);
        if (addToInput) app.Services.Get<IInput>().Add(keyboard);

        return app;
    }

    public static IApp AddRawKeyboardDirectX(this IApp app) => app.AddRawKeyboardDirectX(true);

    public static IApp AddKeyboardDirectX(this IApp app)
    {
        if (!app.Services.Has<IRawKeyboard>())
            app.AddRawKeyboardDirectX(false);

        var keyboard = new Keyboard<RawKeyboardDirectX>((RawKeyboardDirectX)app.Services.Get<IRawKeyboard>());

        app.Services.Add<IKeyboard>(keyboard);
        app.Services.Get<IInput>().Add(keyboard);
        
        return app;
    }
}