using Vivyd.ECS.Systems;
using Vivyd.ECS;

namespace Vivyd.Spaceship;


public class DestroyAllEnemiesDelayedSystem : EntitySystem
{
    With<Enemy> enemy = new();
    Random random = new();

    public override void Execute()
    {
        foreach (var e in GetEntities(enemy))
        {
            e.Add(new DestroyAfter((float)random.NextDouble() + 1));
        }
    }
}