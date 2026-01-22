using Vivyd.ECS;
using Vivyd.ECS.Systems;

namespace Vivyd.Benchmarks;

public class TimerSystem : EntitySystem
{
    View view = ViewEntities.All.With<Timer>().Create();

    public override void Execute()
    {
        foreach (var entity in GetEntities(view))
        {
            entity.Get<Timer>().CurrentTime += Services.Get<Time>().DeltaTime;
        }
    }
}