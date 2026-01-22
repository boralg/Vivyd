using Vivyd.ECS.Standard;
using Vivyd.StandardGame;
using Vivyd.ECS;

namespace Vivyd.Spaceship;

public record Targeting(Transform Target) : Component;

public class TargetedFireSystem : BulletSpawnerSystem
{
    With<Transform, Targeting, FireRate> targeting = new();
    public override void Execute()
    {
        foreach (var e in GetEntities(targeting))
        {
            var (transform, target, fireRate) = e.Get(targeting);

            if (!AddFireCooldown(fireRate)) continue;

            SpawnBullet(transform.Position, target.Target.Position)
                .Add(new Sprite(enemyBullet))
                .Add(new LayerComponent(Services.GetLayer("enemyBullets")))
                .Add(new Movement(400f))
                .Add(new CanHit<Spaceship>())
                ;
        }
    }
}