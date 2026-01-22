using Vivyd.Inputs.DirectX;
using Vivyd.Inputs.DirectX.AppBuilder;
using Vivyd.Inputs.Mice;
using Vivyd.Inputs.Mice.DirectX;
using Vivyd.Windowing;

namespace Vivyd.Inputs.Keyboards.DirectX.AppBuilder;

public static class MouseDirectXAppBuilder
{
    static IApp AddRawMouseDirectX(this IApp app, bool addToInput)
    {
        if (!app.Services.Has<IInput>())
            app.AddInputDirectX();

        var mouse = new RawMouseDirectX((InputDirectX)app.Services.Get<IInput>());

        app.Services.Add<IRawMouse>(mouse);
        if (addToInput) app.Services.Get<IInput>().Add(mouse);

        return app;
    }

    public static IApp AddRawMouseDirectX(this IApp app) => app.AddRawMouseDirectX(true);

    public static IApp AddMouseDirectX(this IApp app)
    {
        if (!app.Services.Has<IRawMouse>())
            app.AddRawMouseDirectX(false);

        var mouse = new Mouse<RawMouseDirectX>((RawMouseDirectX)app.Services.Get<IRawMouse>(),
            app.Services.Get<IWindow>());
        
        app.Services.Add<IMouse>(mouse);
        app.Services.Get<IInput>().Add(mouse);

        return app;
    }


    static IApp AddRawCursorWinForms(this IApp app, bool addToInput)
    {
        var cursor = new RawCursorWinForms(app.Services.Get<IWindow>());

        app.Services.Add<IRawCursor>(cursor);
        if (addToInput) app.Services.Get<IInput>().Add(cursor);

        return app;
    }

    public static IApp AddRawCursorWinForms(this IApp app) => app.AddRawCursorWinForms(true);

    public static IApp AddCursorWinForms(this IApp app)
    {
        if (!app.Services.Has<IRawCursor>())
            app.AddRawCursorWinForms(false);

        var cursor = new Cursor<RawCursorWinForms>((RawCursorWinForms)app.Services.Get<IRawCursor>(), app.Services.Get<IWindow>());

        app.Services.Add<ICursor>(cursor);
        app.Services.Get<IInput>().Add(cursor);

        return app;
    }
}