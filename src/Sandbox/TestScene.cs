using Vivyd;
using Vivyd.AssetLoaders;
using Vivyd.ECS;
using Vivyd.ECS.Scenes;
using Vivyd.ECS.Standard;
using Vivyd.ECS.Systems;
using Vivyd.Graphics;
using Vivyd.Inputs.Keyboards;
using Vivyd.Inputs.Mice;
using Vivyd.Rendering;
using Vivyd.Rendering.SpriteRendering;
using Vivyd.Windowing;

namespace Sandbox;

public class TestScene : Scene
{
    public override void Initialize(StandardRootPhase RootPhase)
    {
        RootPhase.StartPhase
            .Add(new AssetLoaderSystem())
            .Add(new CameraSpawnerSystem())
            .Add(new MoonSpawnerSystem());

        RootPhase.UpdatePhase
            .Add(new FullscreenSystem())
            .Add(new MouseControllerSystem());
    }

    class AssetLoaderSystem : EntitySystem
    {
        public override void Execute()
        {
            var assets = Services.Get<IAssetDirectoryLoader>().Load("Assets");
            Services.Add(assets!);
        }
    }

    class CameraSpawnerSystem : EntitySystem
    {
        public override void Execute()
        {
            var layer1 = Services.Get<ILayerStack>().Add("layer1");

            var camSize = new Vector2(128, 72);

            var camEntity = SpawnNew();
            camEntity.Add(new Transform(new( 0, 0), 0.2f));
            //camEntity.Add(new InputController(10));

            var camera = new Camera(camSize.X, camSize.Y);
            camera.VisibleLayers.Add(layer1);
            camEntity.Add(camera);

            SpawnNew()
                .Add(new ViewportBounds(new(0, 0, 1, 1)))
                .Add(new CameraDisplay(camEntity, 1280, 720))
                .Add(new WindowSizedResolution())
                .Add(new PreserveAspectRatio())
                .Add(new ClearColor(Color.CornflowerBlue))
                .Add(new DisplayToWorld())
                .AddTag("mainCamera");
        }
    }

    class MoonSpawnerSystem : EntitySystem
    {
        public override void Execute()
        {
            var moon = Services.Get<IAssetBundle>().Get<ITexture>("Textures/test-moon")!;
            var moonSprite = new SpriteTexture(moon, 10);

            SpawnNew()
                .Add(new Transform(new(10f, 0f)))
                .Add(new Sprite(moonSprite))
                .Add(new LayerComponent(Services.Get<ILayerStack>().Get("layer1")));

            var tint = Services.Get<SpriteMaterials>().Tinted with { Color = Color.Red };

            SpawnNew()
                .Add(new Transform(new(-10f, 0f)))
                .Add(new Sprite(moonSprite))
                .Add(new SpriteMaterialComponent(tint))
                .Add(new LayerComponent(Services.Get<ILayerStack>().Get("layer1")))
                .AddTag("mouseControllable");
        }
    }

    class FullscreenSystem : EntitySystem
    {
        public override void Execute()
        {
            if (Services.Get<IKeyboard>().IsPressed(Key.F11))
            {
                var window = Services.Get<IWindow>();
                window.IsFullscreen = !window.IsFullscreen;
            }
        }
    }

    class MouseControllerSystem : EntitySystem
    {
        View controllableView = ViewEntities.All.With<Transform>().TaggedWith("mouseControllable").Create();
        View displayView = ViewEntities.All.With<DisplayToWorld>().TaggedWith("mainCamera").Create();

        public override void Execute()
        {
            if (!Services.Get<IMouse>().IsDown(Button.Left)) return;

            var controllables = GetEntities(controllableView);
            var display = GetEntities(displayView)[0];
            foreach (var controllable in controllables)
            {
                controllable.Get<Transform>().Position =
                    display.Get<DisplayToWorld>().Map(Services.Get<ICursor>().Position);
            }
        }
    }
}