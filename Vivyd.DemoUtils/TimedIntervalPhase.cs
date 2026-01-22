using Vivyd.ECS;
using Vivyd.ECS.Systems;

namespace Vivyd.DemoUtils;

public record Timer(float Elapsed) : Component
{
    public float Elapsed = Elapsed;

    public void Reset()
    {
        Elapsed = 0;
    }
}

public record IntervalTimer(float Elapsed, float Interval) : Timer(Elapsed)
{
    public float Interval = Interval;

    public bool Expired() => Elapsed > Interval;
}

public class TimerUpdateSystem<T> : EntitySystem where T : Timer
{
    With<T> timer = new();
    public override void Execute()
    {
        foreach (var t in GetEntities(timer))
        {
            t.Get<T>().Elapsed += Services.Get<Time>().DeltaTime;
        }
    }
}

public class TimedUpdatePhase<T> : Phase<EntitySystem> where T : IntervalTimer
{
    With<T> timer = new();

    public override void Execute()
    {
        var timer = GetEntities(this.timer)[0].Get(this.timer);
        while (timer.Elapsed > timer.Interval)
        {
            timer.Elapsed -= timer.Interval;
            base.Execute();
        }
    }
}
