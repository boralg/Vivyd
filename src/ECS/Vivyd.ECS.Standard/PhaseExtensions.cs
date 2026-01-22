using Vivyd.ECS.Systems;

namespace Vivyd.ECS.Standard;

public static class PhaseExtensions
{
    public static Phase<T> Add<T>(this Phase<T> phase, params T[] systems) where T : EntitySystem
    {
        foreach (var system in systems)
        {
            phase.Add(system);
        }

        return phase;
    }
}