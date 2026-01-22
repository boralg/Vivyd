using Vivyd.ECS.Standard;
using Vivyd.ECS.Systems;
using Vivyd.Rendering;

namespace Vivyd.Snake;

public class CameraSpawnerSystem : EntitySystem
{
    public override void Execute()
    {
        var background = Services.Get<ILayerStack>().Add("background");
        var foreground = Services.Get<ILayerStack>().Add("foreground");
        var foreground2 = Services.Get<ILayerStack>().Add("foreground2");
        var ui = Services.Get<ILayerStack>().Add("ui");

        var worldCamSize = Vector2.One * WorldSettings.TILE_SIZE * WorldSettings.MAP_SIZE;

        var worldCamEntity = SpawnNew();
        worldCamEntity.Add(new Transform(new(0, 0)));

        var worldCamera = new Camera(worldCamSize.X, worldCamSize.Y);
        worldCamera.VisibleLayers.Add(background);
        worldCamera.VisibleLayers.Add(foreground);
        worldCamera.VisibleLayers.Add(foreground2);
        worldCamEntity.Add(worldCamera);

        SpawnNew()
            .Add(new ViewportBounds(new(0, 0, 1f, 1f)))
            .Add(new CameraDisplay(worldCamEntity, 10, 10))
            .Add(new WindowSizedResolution())
            .Add(new PreserveAspectRatio())
            .Add(new ClearColor(Color.CornflowerBlue))
            .Add(new DisplayToWorld())
            .AddTag("mainCamera");


        var uiCamSize = Vector2.One;

        var uiCamEntity = SpawnNew();
        uiCamEntity.Add(new Transform(new(0.5f, 1f)));

        var uiCamera = new Camera(uiCamSize.X, uiCamSize.Y);
        uiCamera.VisibleLayers.Add(ui);
        uiCamEntity.Add(uiCamera);

        SpawnNew()
            .Add(new ViewportBounds(new(0, 0, 1f, 1f)))
            .Add(new CameraDisplay(uiCamEntity, 10, 10))
            .Add(new WindowSizedResolution())
            .Add(new PreserveAspectRatio())
            .Add(new ClearColor(Color.Transparent))
            .Add(new DisplayToWorld())
            .AddTag("uiCamera");
    }
}
