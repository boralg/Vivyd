using Vivyd.ECS;
using Vivyd.ECS.Standard;
using Vivyd.ECS.Systems;
using Vivyd.Rendering.SpriteRendering;
using Vivyd.StandardGame;

namespace Vivyd.Snake;


public class AppleSpawnerSystem : EntitySystem
{
    With<Solid, DiscretePosition> solid = new();

    Random random = new Random();

    public override void Execute()
    {
        var solids = GetEntities(solid);

        (int x, int y) applePos = (0, 0);
        bool inSolid = true;
        while (inSolid)
        {
            applePos = (random.Next(WorldSettings.MAP_SIZE), random.Next(WorldSettings.MAP_SIZE));
            inSolid = false;

            foreach (var s in solids)
            {
                var pos = s.Get<DiscretePosition>();
                if (pos.X == applePos.x && pos.Y == applePos.y)
                {
                    inSolid = true;
                    break;
                }
            }
        }

        var applePosDiscrete = new DiscretePosition(applePos.x, applePos.y);
        SpawnNew()
            .Add(new Transform(applePosDiscrete.ToPosition()))
            .Add(applePosDiscrete)
            .Add(new Sprite(new SpriteTexture(Services.GetTexture("apple")!)))
            .Add(new LayerComponent(Services.GetLayer("foreground")))
            .Add(new Apple())
            ;
    }
}
