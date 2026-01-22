using Vivyd.ECS;
using Vivyd.ECS.Systems;

namespace Vivyd.StandardGame;

public record SharedSystem<T>(T System) : Component where T : EntitySystem;

public class SharedSystemSubmitSystem<T> : EntitySystem where T : EntitySystem
{
    T system;

    public SharedSystemSubmitSystem(T system)
    {
        this.system = system;
    }

    public override void Execute()
    {
        SpawnNew().Add(new SharedSystem<T>(system));
    }
}

public static class PhaseSharedSystemExtensions
{
    public static Phase<EntitySystem> Share<T>(this Phase<EntitySystem> phase, T system) where T : EntitySystem
    {
        var x = new SharedSystemSubmitSystem<T>(system);
        return phase.Add(x);
    }
}