using Vivyd.ECS.Systems;
using Vivyd.ECS;
using Vivyd.Rendering.SpriteRendering;
using Vivyd.StandardGame;
using Vivyd.ECS.Standard;

namespace Vivyd.Spaceship;

public abstract class BulletSpawnerSystem : EntitySystem
{
    protected SpriteTexture playerBullet, enemyBullet;

    protected override void OnInitialize()
    {
        base.OnInitialize();

        playerBullet = new(Services.GetTexture("bullet")!);
        enemyBullet = new(Services.GetTexture("enemy_bullet")!);
    }

    protected bool AddFireCooldown(FireRate fireRate)
    {
        if (fireRate.Elapsed < fireRate.Interval)
            return false;

        fireRate.Reset();
        return true;
    }

    protected Entity SpawnBullet(Vector2 position, Vector2 target)
    {
        var d = target - position;

        return SpawnNew()
            .Add(new Transform(position, MathF.Atan2(d.Y, d.X), new(1, 1)))
            .Add(Hitbox.FromTexture(Services.GetTexture("bullet")!))
            .Add(new Movement(400f))
            .Add(new ForwardMovementController())
            .Add(new Bullet());
    }
}
