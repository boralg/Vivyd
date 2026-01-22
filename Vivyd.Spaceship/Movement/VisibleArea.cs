using Vivyd.ECS;
using Vivyd.ECS.Standard;
using Vivyd.ECS.Systems;

namespace Vivyd.Spaceship;

public record ConstrainedToVisibleArea : Component;

public class ConstrainToVisibleAreaSystem : EntitySystem
{
    With<Transform, ConstrainedToVisibleArea> transform = new();
    public override void Execute()
    {
        foreach (var e in GetEntities(transform)) 
        {
            e.Get<Transform>().Position = Vector2.Clamp(e.Get<Transform>().Position,
                    -new Vector2(WorldSettings.WORLD_WIDTH, WorldSettings.WORLD_HEIGHT) / 2,
                    new Vector2(WorldSettings.WORLD_WIDTH, WorldSettings.WORLD_HEIGHT) / 2);
        }
    }
}

public class DestroyOutsideVisibleAreaSystem<T> : EntitySystem where T : Component
{
    With<Transform, T> transform = new();
    public override void Execute()
    {
        var screen = new RectangleF(-new Vector2(WorldSettings.WORLD_WIDTH, WorldSettings.WORLD_HEIGHT) / 2,
                    new Vector2(WorldSettings.WORLD_WIDTH, WorldSettings.WORLD_HEIGHT) / 2);

        foreach (var e in GetEntities(transform))
        {
            if (!screen.Contains(e.Get<Transform>().Position))
                e.Destroy();
        }
    }
}
