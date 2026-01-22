namespace Vivyd.Loops.AppBuilder;

public static class LoopsAppBuilder
{
    public static void Run(this IApp app, Action<Time> update, Action<Time> draw) => 
        app.Run(new VariableLoop(update, draw));

    public static void RunFixed(this IApp app, Action<Time> update, Action<Time> draw, double targetFramerate) =>
        app.Run(new FixedLoop(update, draw, targetFramerate));

    public static void Run(this IApp app, AppLoop loop)
    {
        if (app.Services.Has<IFrameSource>())
        {
            loop.Run(app.Services.Get<IFrameSource>());
            return;
        }

        var frameSource = new HeadlessFrameSource();
        app.Closing += frameSource.Stop;

        loop.Run(frameSource);
    }
}