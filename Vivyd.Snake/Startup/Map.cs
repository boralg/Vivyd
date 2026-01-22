using Vivyd.ECS.Standard;
using Vivyd.ECS.Systems;
using Vivyd.Rendering.SpriteRendering;
using Vivyd.StandardGame;

namespace Vivyd.Snake;

public class GroundSpawnerSystem : EntitySystem
{
    public override void Execute()
    {
        Vector2 lowerLeftCorner = -Vector2.One * (WorldSettings.TILE_SIZE * WorldSettings.MAP_SIZE / 2 - (WorldSettings.TILE_SIZE / 2));
        var tile1 = new SpriteTexture(Services.GetTexture("ground1")!);
        var tile2 = new SpriteTexture(Services.GetTexture("ground2")!);

        for (int x = 0; x < WorldSettings.MAP_SIZE; x++)
        {
            for (int y = 0; y < WorldSettings.MAP_SIZE; y++)
            {
                var tile = (x + y) % 2 == 0 ? tile1 : tile2;

                SpawnNew()
                    .Add(new Transform(lowerLeftCorner + new Vector2(x, y) * WorldSettings.TILE_SIZE))
                    .Add(new Sprite(tile))
                    .Add(new LayerComponent(Services.GetLayer("background")));
            }
        }
    }
}

public class WallSpawnerSystem : EntitySystem
{
    public override void Execute()
    {
        Vector2 lowerLeftCorner = -Vector2.One * (WorldSettings.TILE_SIZE * WorldSettings.MAP_SIZE / 2 - (WorldSettings.TILE_SIZE / 2));
        var wall = new SpriteTexture(Services.GetTexture("wall")!);

        for (int x = 0; x < WorldSettings.MAP_SIZE; x++)
        {
            for (int y = 0; y < WorldSettings.MAP_SIZE; y++)
            {
                if (x > 0 && x < WorldSettings.MAP_SIZE - 1 && y > 0 && y < WorldSettings.MAP_SIZE - 1)
                    continue;

                SpawnNew()
                    .Add(new Transform(lowerLeftCorner + new Vector2(x, y) * WorldSettings.TILE_SIZE))
                    .Add(new DiscretePosition(x, y))
                    .Add(new Sprite(wall))
                    .Add(new LayerComponent(Services.GetLayer("foreground")))
                    .Add(new Wall());
            }
        }
    }
}
