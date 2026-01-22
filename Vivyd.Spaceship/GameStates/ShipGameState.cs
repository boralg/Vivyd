using Vivyd.DemoUtils;

namespace Vivyd.Spaceship;

public enum ShipGameState
{
    Running,
    Paused,
    OverCutscene,
    Over
}

public record GameState(ShipGameState State) : State
{
    public ShipGameState State = State;
}