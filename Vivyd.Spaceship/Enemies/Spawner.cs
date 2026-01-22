using Vivyd.ECS.Standard;
using Vivyd.ECS.Systems;
using Vivyd.Spritesheets.ECS.Components;
using Vivyd.Spritesheets;
using Vivyd.StandardGame;
using Vivyd.ECS;
using Vivyd.DemoUtils;

namespace Vivyd.Spaceship;

public record NormalEnemySpawnTimer(float Elapsed, float Interval) : IntervalTimer(Elapsed, Interval);
public record ShooterEnemySpawnTimer(float Elapsed, float Interval) : IntervalTimer(Elapsed, Interval);

public abstract class EnemySpawnerSystem : EntitySystem
{
    With<Transform, Spaceship> spaceship = new();
    Random random = new();

    public Entity SpawnEnemy()
    {
        return SpawnNew()
            .Add(new Transform(RandomPosition()))
            .Add(new Hitbox(new(-16, -16, 32, 32)))
            .Add(new LayerComponent(Services.GetLayer("enemies")))
            .Add(new SpritesheetAnimation(0.1f))
            .Add(new FacingTowards(GetEntities(spaceship)[0].Get<Transform>()))
            .Add(new Separating(4 * 16))
            .Add(new ForwardMovementController())
            .Add(new CanHit<Spaceship>())
            ;
    }

    Vector2 RandomPosition()
    {
        const float borderX = WorldSettings.WORLD_WIDTH / 2 + 32;
        const float borderY = WorldSettings.WORLD_HEIGHT / 2 + 32;

        var coord = random.NextDouble() - 0.5;

        if (random.Next(2) == 0)
            return new(RandomBorder(borderX), (float)(coord * WorldSettings.WORLD_HEIGHT));

        return new((float)(coord * WorldSettings.WORLD_WIDTH), RandomBorder(borderY));

        float RandomBorder(float border) => random.Next(2) == 0 ? border : -border;
    }
}

public class NormalEnemySpawnerSystem : EnemySpawnerSystem
{
    public override void Execute()
    {
        SpawnEnemy()
            .Add(new Spritesheet(new SpritesheetTexture(Services.Get<IAssetBundle>().Get<ITextureAtlas<int>>("enemy1")!, 1), 0))
            .Add(new Movement(150f))
            .Add(new DesiredDirection(Vector2.UnitX, 2f))
            .Add(new NormalEnemy())
            .Add(new WorthPoints(10))
            ;
    }
}

public class ShooterEnemySpawnerSystem : EnemySpawnerSystem
{
    With<Transform, Spaceship> spaceship = new();
    public override void Execute()
    {
        var ship = GetEntities(spaceship)[0];

        SpawnEnemy()
            .Add(new Spritesheet(new SpritesheetTexture(Services.Get<IAssetBundle>().Get<ITextureAtlas<int>>("enemy2")!, 1), 0))
            .Add(new Movement(100f))
            .Add(new DesiredDirection(Vector2.UnitX, 6f))
            .Add(new FireRate(1f))
            .Add(new Targeting(ship.Get<Transform>()))
            .Add(new ShooterEnemy())
            .Add(new WorthPoints(25))
            ;
    }
}