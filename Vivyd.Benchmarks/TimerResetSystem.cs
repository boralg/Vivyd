using Vivyd.ECS.Systems;
using Vivyd.ECS;

namespace Vivyd.Benchmarks;

public class TimerResetSystem : EntitySystem
{
    View view;
    string timerTag;


    public TimerResetSystem(string timerTag)
    {
        this.timerTag = timerTag;
        view = ViewEntities.All.With<Timer>().TaggedWith(timerTag).Create();
    }

    public override void Execute()
    {
        foreach (var entity in GetEntities(view))
        {
            entity.Get<Timer>().CurrentTime = 0;
        }
    }
}