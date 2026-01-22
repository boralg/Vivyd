using Vivyd.ECS;
using Vivyd.ECS.Systems;

namespace Vivyd.Snake;

public record BreadcrumbSpawner : Component;

public class BreadcrumbSpawnerSystem : EntitySystem
{
    With<BreadcrumbSpawner> spawner = new();
    With<BreadcrumbMap> maps = new();

    public override void Execute()
    {
        foreach (var spawner in GetEntities(spawner))
        {
            var (position, movement) = spawner.Get<DiscretePosition, DirectionalMovement>();

            foreach (var m in GetEntities(maps))
            {
                m.Get<BreadcrumbMap>().Map[position.X, position.Y] = movement.CurrentDirection;
            }
        }
    }
}


public record BreadcrumbFollower : Component;

public class BreadcrumbFollowerSystem : EntitySystem
{
    With<BreadcrumbFollower> follower = new();
    With<BreadcrumbMap> map = new();

    public override void Execute()
    {
        foreach (var follower in GetEntities(follower))
        {
            var (position, movement) = follower.Get<DiscretePosition, DirectionalMovement>();

            foreach (var m in GetEntities(map))
            {
                var newDirection = m.Get(map).Map[position.X, position.Y];
                movement.CurrentDirection = newDirection;
            }
        }
    }
}