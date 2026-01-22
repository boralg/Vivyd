using Vivyd.Assets.AppBuilder;
using Vivyd.Audio.Silk.AppBuilder;
using Vivyd.ECS.Scenes;
using Vivyd.ECS.Scenes.AppBuilder;
using Vivyd.Graphics.DirectX.AppBuilder;
using Vivyd.Inputs.Keyboards.DirectX.AppBuilder;
using Vivyd.Rendering.AppBuilder;
using Vivyd.Windowing.Silk.AppBuilder;
using Vivyd.Windowing.WinForms.AppBuilder;
using Vivyd.Loops.AppBuilder;

namespace Vivyd.StandardGame.AppBuilder;

public record struct WindowDescription(int Width = 1280, int Height = 720, string Title = "Game");
public enum Backend
{
    DirectX
}

public static class StandardGameAppBuilder
{
    public static IApp CreateGame(this IApp app, WindowDescription windowDescription, Backend backend)
    {
        app.AddDefaultAssetManagement();

        if (backend == Backend.DirectX)
        {
            app.AddGraphicsDirectX();
        }
        
        app.AddSpriteMaterials()
            .AddSpriteRenderer()
            .AddMeshMaterials()
            .AddMeshRenderer()
            .AddTextRenderer()
            .AddAudioOpenAL()
            .AddScenes();

        if (backend == Backend.DirectX)
        {
            app.AddScreenWinForms()
                .AddWindowSilk(windowDescription.Width, windowDescription.Height, windowDescription.Title)
                .AddKeyboardDirectX()
                .AddMouseDirectX()
                .AddCursorWinForms();
        }
        
        return app;
    }

    public static void Run(this IApp app, Scene startingScene)
    {
        var sceneManager = app.Services.Get<ISceneManager>();
        sceneManager.Load(startingScene);

        app.Run(sceneManager.Update, sceneManager.Draw);
    }
}