using Vivyd.DemoUtils;
using Vivyd.ECS.Scenes;
using Vivyd.ECS.Standard;

namespace Vivyd.Snake;

public class SnakeScene : Scene
{
    public override void Initialize(StandardRootPhase RootPhase)
    {
        RootPhase.StartPhase.Add(
            new HighScoreLoadSystem(),
            new CameraSpawnerSystem(),
            new GroundSpawnerSystem(),
            new WallSpawnerSystem(),
            new SnakeSpawnerSystem(),
            new AppleSpawnerSystem(),
            new ScoreCounterSpawnerSystem(),
            new SingleComponentSpawnerSystem<GameState>(new(SnakeGameState.Running)),
            new SingleComponentSpawnerSystem<MovementTickTimer>(new())
        );

        var statePhase = new OnStatePhase<GameState>();

        SetUpPause(statePhase);
        SetUpOver(statePhase);

        statePhase.On(new(SnakeGameState.Running)).Update.Add(
            new GamePauseSystem(),
            new TimerUpdateSystem<MovementTickTimer>(),
            new DirectionControllerSystem(),

            new TimedUpdatePhase<MovementTickTimer>().Add(
                //new AutoDirectionControllerSystem(),
                new DirectionalSteeringSystem(),

                new BreadcrumbSpawnerSystem(),
                new BreadcrumbFollowerSystem(),
                new DirectionalMovementSystem(),

                new BreadcrumbSnakeAlignerSystem(),
                new SnakeTailUnpauseSystem(),

                new CollisionPhase(RootPhase.World).Add(
                    new SoundPlaySystem("death"),
                    new GameOverSystem()
                ),

                new DiscretePositionToTransformSystem(),

                new AppleEatSpriteSystem(),
                new AppleEatPhase(RootPhase.World).Add(
                    new SnakeGrowSystem(),
                    new AppleSpawnerSystem(),
                    new SoundPlaySystem("pickup"),
                    new ScoreIncreaseSystem()
                )
            )
        );

        RootPhase.UpdatePhase
            .Add(new FullscreenToggleSystem())
            .Add(statePhase);
    }

    void SetUpPause(OnStatePhase<GameState> statePhase)
    {
        var pause = statePhase.On(new(SnakeGameState.Paused));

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
        var over = statePhase.On(new(SnakeGameState.Over));

        over.Enter.Add(
            new HighScoreSaveSystem(),
            new HighScoreTextSpawnerSystem(),
            new PressRestartTextSpawnerSystem()
        );
        over.Update.Add(
            new GameExitSystem(),
            new GameStartSystem(),
            new RainbowUpdateSystem()
        );
    }
}