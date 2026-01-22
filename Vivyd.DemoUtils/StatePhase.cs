using Vivyd.ECS.Systems;
using Vivyd.ECS;

namespace Vivyd.DemoUtils;

public record State : Component;

public class StatePhase
{
    public Phase<EntitySystem> Enter { get; } = new();
    public Phase<EntitySystem> Update { get; } = new();
    public Phase<EntitySystem> Exit { get; } = new();
}

public class OnStatePhase<T> : Phase<EntitySystem> where T : State
{
    With<T> stateController = new();
    Dictionary<T, StatePhase> phases = new();

    T previousState = null;

    public StatePhase On(T state) 
    {
        if (!phases.TryGetValue(state, out var phase))
        {
            phase = new();
            phases.Add(state, phase);

            Add(phase.Enter);
            Add(phase.Update);
            Add(phase.Exit);
        }

        return phase;
    }

    public override void Execute()
    {
        var state = GetEntities(stateController)[0].Get(stateController);

        if (state != previousState)
        {
            if (previousState is not null)
                phases[previousState].Exit.Execute();
            
            phases[state].Enter.Execute();

            previousState = state with { };
        }

        phases[state].Update.Execute();
    }
}