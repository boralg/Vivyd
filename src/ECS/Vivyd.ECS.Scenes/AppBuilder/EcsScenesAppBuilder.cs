namespace Vivyd.ECS.Scenes.AppBuilder;

public static class EcsScenesAppBuilder
{
    public static IApp AddScenes(this IApp app)
    {
        app.Services.Add<ISceneManager>(new SceneManager(app));
        return app;
    }
}