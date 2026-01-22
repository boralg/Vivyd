using Vivyd.ECS;
using Vivyd.DemoUtils;

namespace Vivyd.Spaceship;

public record FireRate : IntervalTimer
{
    public FireRate(float cooldown) : base(0, cooldown) { }
}

public record Bullet : Component;