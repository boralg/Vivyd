using Vivyd;
using Vivyd.DemoUtils;
using Vivyd.ECS.Standard;
using Vivyd.ECS.Systems;
using Vivyd.Rendering;
using Vivyd.Snake;
using Vivyd.StandardGame;
using Vivyd.TextRendering;

public class ScoreCounterSpawnerSystem : EntitySystem
{
    public override void Execute()
    {
        var font = Services.Get<IAssetBundle>().Get<IFont>("kongtext/kongtext")!.OfSize(8);
        var size = font.Measure("0");

        var worldScale = 1f / WorldSettings.MAP_SIZE / WorldSettings.TILE_SIZE * 16 * 10;

        var height = 0.09f * worldScale;
        var scale = height / size.Y;
        size *= scale;

        var pos = new Vector2(-0.5f, 1f) + new Vector2(-0.435f + 0.5f, -1f + 0.89f) * worldScale;
        pos.X -= size.X / 2;

        SpawnNew()
            .Add(new Transform(pos, 0, Vector2.One * scale))
            .Add(new ScoreDisplay(0, font))
            .Add(new SpriteMaterialComponent(Services.Get<SpriteMaterials>().Default with { TextureSampler = new() }))
            .Add(new LayerComponent(Services.GetLayer("ui")));
    }
}
