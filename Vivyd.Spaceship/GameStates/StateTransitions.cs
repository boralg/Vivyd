using Vivyd.ECS.Scenes;
using Vivyd.ECS.Systems;
using Vivyd.ECS;
using Vivyd.Inputs.Keyboards;
using Vivyd.StandardGame;
using Vivyd.Inputs.Mice;
using Vivyd.Spaceship;

public class GameStartSystem : EntitySystem
{
    With<GameState> state = new();
    With<GlobalSkyOffset> skyOffset = new();

    public override void Execute()
    {
        if (!Services.Get<IMouse>().IsPressed(Button.Left)) return;

        foreach (var e in GetEntities(state))
        {
            e.Get(state).State = ShipGameState.Running;
        }

        var skyPos = GetEntities(skyOffset)[0].Get(skyOffset).Offset;
        Services.Get<ISceneManager>().Load(new StartCutscene(skyPos));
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
            if (e.Get(state).State == ShipGameState.Running)
                e.Get(state).State = ShipGameState.Paused;
            else e.Get(state).State = ShipGameState.Running;
        }

        Services.GetAudio("pause")!.Play();
    }
}

public class GameOverCutsceneOnDeathSystem : EntitySystem
{
    With<GameState> state = new();
    With<Spaceship> spaceship = new();

    public override void Execute()
    {
        if (GetEntities(spaceship).Length > 0) return;

        foreach (var e in GetEntities(state))
        {
            e.Get(state).State = ShipGameState.OverCutscene;
        }

        //Services.GetAudio("pause")!.Play();
    }
}

public class GameOverSystem : EntitySystem
{
    With<GameState> state = new();
    public override void Execute()
    {
        foreach (var e in GetEntities(state))
        {
            e.Get(state).State = ShipGameState.Over;
        }
    }
}