using Vivyd.DemoUtils;

namespace Vivyd.Snake;

public enum SnakeGameState
{
    Running,
    Paused,
    Over
}

public record GameState(SnakeGameState State) : State
{
    public SnakeGameState State = State;
}