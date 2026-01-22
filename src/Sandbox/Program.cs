using Serilog;
using Sandbox;
using Vivyd.App;
using Vivyd.Assets.AppBuilder;
using Vivyd.Audio.Silk.AppBuilder;
using Vivyd.ECS.Scenes;
using Vivyd.ECS.Scenes.AppBuilder;
using Vivyd.Graphics.DirectX.AppBuilder;
using Vivyd.Inputs.Keyboards.DirectX.AppBuilder;
using Vivyd.Loops.AppBuilder;
using Vivyd.Rendering.AppBuilder;
using Vivyd.Windowing.Silk.AppBuilder;
using Vivyd.Windowing.WinForms.AppBuilder;

DataSaveLoadTest.Run();

Log.Logger = new LoggerConfiguration()
    .ReadFrom.AppSettings()
    .CreateLogger();

var app = new App()
    .AddDefaultAssetManagement()
    .AddGraphicsDirectX()
    .AddSpriteMaterials()
    .AddSpriteRenderer()
    .AddMeshMaterials()
    .AddMeshRenderer()
    .AddTextRenderer()
    .AddAudioOpenAL()
    .AddScenes()
    .AddScreenWinForms()
    .AddWindowSilk(1280, 720, "Game")
    .AddKeyboardDirectX()
    .AddMouseDirectX()
    .AddCursorWinForms();

var sceneManager = app.Services.Get<ISceneManager>();

var testScene = new TestScene();
sceneManager.Load(testScene);

app.Run(sceneManager.Update, sceneManager.Draw);