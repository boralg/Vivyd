using Vivyd.ECS;
using Vivyd.ECS.Systems;

namespace Vivyd.DemoUtils;

public class SingleComponentSpawnerSystem<T> : EntitySystem where T : Component
{
    T component;
    public SingleComponentSpawnerSystem(T component)
    {
        this.component = component;
    }
    public override void Execute()
    {
        SpawnNew().Add(component);
    }
}
