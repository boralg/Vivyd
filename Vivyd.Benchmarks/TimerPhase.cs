using Vivyd.ECS;
using Vivyd.ECS.Systems;

namespace Vivyd.Benchmarks;

public class TimerPhase : Phase<EntitySystem>
{
    float timerInterval;

    View timerView;

    public TimerPhase(World world, string timerTag, float timerInterval) : base(world)
    {
        this.timerInterval = timerInterval;
        timerView = ViewEntities.All.With<Timer>().TaggedWith(timerTag).Create();
    }

    public override void Execute()
    {
        var timer = GetEntities(timerView)[0].Get<Timer>();
        if (timer.CurrentTime < timerInterval) return;

        base.Execute();
    }
}