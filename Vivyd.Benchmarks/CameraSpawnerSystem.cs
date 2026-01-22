using Vivyd.ECS.Standard;
using Vivyd.ECS.Systems;
using Vivyd.Rendering;

namespace Vivyd.Benchmarks;

public class CameraSpawnerSystem : EntitySystem
{
    public override void Execute()
    {
        var layer1 = Services.Get<ILayerStack>().Add("layer1");

        var camSize = new Vector2(1280, 720);

        var camEntity = SpawnNew();
        camEntity.Add(new Transform(new(0, 0)));

        var camera = new Camera(camSize.X, camSize.Y);
        camera.VisibleLayers.Add(layer1);
        camEntity.Add(camera);

        SpawnNew()
            .Add(new ViewportBounds(new(0, 0, 1f, 1f)))
            .Add(new CameraDisplay(camEntity, 1280, 720))
            .Add(new WindowSizedResolution())
            .Add(new PreserveAspectRatio())
            .Add(new ClearColor(Color.CornflowerBlue))
            .Add(new DisplayToWorld())
            .AddTag("mainCamera");
    }
}