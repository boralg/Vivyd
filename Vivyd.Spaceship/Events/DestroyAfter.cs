using Vivyd.ECS.Systems;
using Vivyd.ECS;
using Vivyd.DemoUtils;

namespace Vivyd.Spaceship;


public record DestroyAfter : IntervalTimer
{
    public DestroyAfter(float amount) : base(0, amount) { }
}

public class DestroyAfterPhase<T> : Phase<OnDestroySystem> where T : Component
{
    With<T, DestroyAfter> destroyAfter = new();

    public override void Execute()
    {
        foreach (var e in GetEntities(destroyAfter))
        {
            if (e.Get<DestroyAfter>().Expired())
            {
                e.Destroy();

                foreach (var system in Systems)
                    system.Execute(e);
            }
        }
    }
}