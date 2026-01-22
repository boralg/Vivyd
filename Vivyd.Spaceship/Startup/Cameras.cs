using Vivyd.ECS.Standard;
using Vivyd.ECS.Systems;
using Vivyd.Rendering;
using Vivyd.StandardGame;
using Vivyd.ECS;

namespace Vivyd.Spaceship;

public class CameraSpawnerSystem : EntitySystem
{
    public override void Execute()
    {
        var sky = Services.Get<ILayerStack>().Add("sky");
        var enemies = Services.Get<ILayerStack>().Add("enemies");
        var enemyBullets = Services.Get<ILayerStack>().Add("enemyBullets");
        var player = Services.Get<ILayerStack>().Add("player");
        var ui = Services.Get<ILayerStack>().Add("ui");

        var skyCamSize = new Vector2(WorldSettings.WORLD_WIDTH, WorldSettings.WORLD_HEIGHT);
        var skyTex = Services.GetTexture("star_far")!;
        var skySize = new Vector2(skyTex.Width, skyTex.Height);

        SpawnCamera((skyCamSize - skySize) / 2, skyCamSize, 16,  9, sky)
            .Add(new ClearColor(Color.Black))
            .AddTag("skyCamera");

        SpawnCamera(Vector2.Zero, new Vector2(16, 9) * 2 * 32, 16, 9, enemies, enemyBullets, player)
            .AddTag("playerCamera");

        SpawnCamera(new(0.5f, 1f), new Vector2(16, 9) / 16f, 16, 9, ui);
    }

    Entity SpawnCamera(Vector2 position, Vector2 size, int width, int height, params ILayer[] layers)
    {
        var camEntity = SpawnNew();
        camEntity.Add(new Transform(position));

        var camera = new Camera(size.X, size.Y);
        foreach (var layer in layers)
            camera.VisibleLayers.Add(layer);
        camEntity.Add(camera);

        return SpawnNew()
            .Add(new ViewportBounds(new(0, 0, 1f, 1f)))
            .Add(new CameraDisplay(camEntity, width, height))
            .Add(new WindowSizedResolution())
            .Add(new PreserveAspectRatio())
            .Add(new ClearColor(Color.Transparent))
            .Add(new DisplayToWorld());
    }
}
