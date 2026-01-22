using Vivyd.ECS.Scenes;
using Vivyd.ECS.Systems;
using Vivyd.ECS;
using Vivyd.Inputs.Keyboards;
using Vivyd.Snake;
using Vivyd.StandardGame;

public class GameStartSystem : EntitySystem
{
    With<GameState> state = new();

    public override void Execute()
    {
        if (!Services.Get<IKeyboard>().IsPressed(Key.Space)) return;

        foreach (var e in GetEntities(state))
        {
            e.Get(state).State = SnakeGameState.Running;
        }

        Services.Get<ISceneManager>().Load(new SnakeScene());
    }
}

public class GamePauseSystem : EntitySystem
{
    With<GameState> state = new();

    public override void Execute()
    {
        if (!Services.Get<IKeyboard>().IsPressed(Key.Escape)) return;

        foreach (var e in GetEntities(state))
        {
            if (e.Get(state).State == SnakeGameState.Running)
                e.Get(state).State = SnakeGameState.Paused;
            else e.Get(state).State = SnakeGameState.Running;
        }

        Services.GetAudio("pause")!.Play();
    }
}

public class GameOverSystem : EntitySystem
{
    With<GameState> state = new();
    public override void Execute()
    {
        foreach (var e in GetEntities(state))
        {
            e.Get(state).State = SnakeGameState.Over;
        }
    }
}