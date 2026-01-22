using Vivyd.ECS.Standard;
using Vivyd.ECS.Systems;
using Vivyd.Rendering.SpriteRendering;
using Vivyd.StandardGame;

namespace Vivyd.Spaceship;

public class CrosshairSpawnerSystem : EntitySystem
{
    public override void Execute()
    {
        SpawnNew()
            .Add(new Transform(Vector2.Zero))
            .Add(new Sprite(new SpriteTexture(Services.GetTexture("crosshair")!)))
            .Add(new LayerComponent(Services.GetLayer("player")))
            .Add(new MouseController())
            .Add(new ConstrainedToVisibleArea())
            .Add(new Crosshair())
            ;
    }
}