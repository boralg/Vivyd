using Vivyd.DemoUtils;
using Vivyd.ECS.Scenes;
using Vivyd.ECS.Standard;
using Vivyd.ECS.Standard.Systems;
using Vivyd.ECS.Systems;
using Vivyd.Spaceship;

using SoundPlaySystem = Vivyd.Spaceship.SoundPlaySystem;

public class SpaceshipScene : Scene
{
    float skyOffset;
    public SpaceshipScene(float skyOffset)
    {
        this.skyOffset = skyOffset;
    }

    public override void Initialize(StandardRootPhase RootPhase)
    {
        RootPhase.StartPhase.Add(
            new HighScoreLoadSystem(),
            new CameraSpawnerSystem(),
            new SkySpawnerSystem(skyOffset),
            new ShipSpawnerSystem(),
            new CrosshairSpawnerSystem(),
            new ScoreCounterSpawnerSystem(),
            new SingleComponentSpawnerSystem<GameState>(new(ShipGameState.Running)),
            new SingleComponentSpawnerSystem<NormalEnemySpawnTimer>(new NormalEnemySpawnTimer(-2.0f, 0.5f)),
            new SingleComponentSpawnerSystem<ShooterEnemySpawnTimer>(new ShooterEnemySpawnTimer(-4.0f, 2.5f))
        );

        var animations = new EntitySystem[] {
            new SkyScrollSystem(),
            new SpritesheetAnimationSystem()
        };

        var inputs = new EntitySystem[] {
            new KeyboardControllerSystem(),
            new KeyboardTiltSystem(),
            new MouseControllerSystem()
        };

        var destroyEnemies = new OnDestroySystem[] {
            new ExplosionParticleSpawnerSystem(),
            new ExplosionParticlesSpawnerSystem(1f),
            new SoundPlaySystem("enemy_death")
        };

        var destroyEffects = new EntitySystem[] {
            new DestroyOutsideVisibleAreaSystem<Bullet>(),
            new DestroyAfterPhase<ExplosionParticle>()
        };

        var destroyPlayer = new EntitySystem[]
        {
            new DestroyOnHitPhase<Spaceship>().Add(
                new ExplosionParticlesSpawnerSystem(10f),
                new SoundPlaySystem("player_death")
            ),
            new GameOverCutsceneOnDeathSystem(),
            
        };

        var bulletFire = new EntitySystem[]
        {
            new SpaceshipFireSystem(),
            new TargetedFireSystem()
        };

        var enemyAi = new DesiredDirectionPhase().Add(
            new FacingTowardsSystem(),
            new SeparationSystem()
        );

        var movement = new EntitySystem[]
        {
            new ForwardMovementSystem(),
            new DirectionalMovementSystem(),
            new ConstrainToVisibleAreaSystem()
        };

        var spawnEnemies = new EntitySystem[]
        {
            new TimedUpdatePhase<NormalEnemySpawnTimer>().Add(
                new NormalEnemySpawnerSystem()
            ),
            new TimedUpdatePhase<ShooterEnemySpawnTimer>().Add(
                new ShooterEnemySpawnerSystem()
            )
        };

        var statePhase = new OnStatePhase<GameState>();

        SetUpPause(statePhase);
        SetUpOver(statePhase);
        SetUpOverCutscene(statePhase, animations, destroyEnemies, destroyEffects, movement);

        statePhase.On(new(ShipGameState.Running)).Update
            .Add(new GamePauseSystem())
            .Add(new TimerUpdateSystem<Vivyd.DemoUtils.Timer>())
            .Add(animations)
            .Add(inputs)
            .Add(new DestroyOnHitPhase<Enemy>()
                .Add(destroyEnemies)
                .Add(new ScoreIncreaseSystem())
            )
            .Add(destroyEffects)
            .Add(destroyPlayer)
            .Add(enemyAi)
            .Add(movement)
            .Add(bulletFire)
            .Add(spawnEnemies);

        RootPhase.UpdatePhase
            .Add(new FullscreenToggleSystem())
            .Add(statePhase)
            ;

        RootPhase.DrawPhase
            .Add(new SpritesheetDrawSystem())
            ;
    }

    void SetUpPause(OnStatePhase<GameState> statePhase)
    {
        var pause = statePhase.On(new(ShipGameState.Paused));

        pause.Enter.Add(
            new PressContinueTextSpawnerSystem()
        );
        pause.Update.Add(
            new GamePauseSystem()
        );
        pause.Exit.Add(
            new UiClearSystem()
        );
    }

    void SetUpOver(OnStatePhase<GameState> statePhase)
    {
        var over = statePhase.On(new(ShipGameState.Over));

        over.Enter.Add(
            new HighScoreSaveSystem(),
            new HighScoreTextSpawnerSystem(),
            new PressRestartTextSpawnerSystem()
        );
        over.Update.Add(
            new GameExitSystem(),
            new GameStartSystem(),
            new SkyScrollSystem(),
            new RainbowUpdateSystem()
        );
    }

    record GameOverAfter(float Interval) : IntervalTimer(0, Interval);

    void SetUpOverCutscene(OnStatePhase<GameState> statePhase, 
        EntitySystem[] animations, OnDestroySystem[] destroyEnemies, EntitySystem[] destroyEffects, EntitySystem[] movement)
    {
        var cutscene = statePhase.On(new(ShipGameState.OverCutscene));

        cutscene.Enter.Add(
            new ClearCrosshairSystem(),
            new DestroyAllEnemiesDelayedSystem(),
            new SingleComponentSpawnerSystem<GameOverAfter>(new(2.5f))
        );
        cutscene.Update
            .Add(new TimerUpdateSystem<Vivyd.DemoUtils.Timer>())
            .Add(animations)
            .Add(new DestroyAfterPhase<Enemy>()
                .Add(destroyEnemies)
            )
            .Add(destroyEffects)
            .Add(movement)
            .Add(new TimedUpdatePhase<GameOverAfter>()
                .Add(new GameOverSystem())
            )
            ;
    }
}
