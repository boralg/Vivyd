using Vivyd.ECS;

namespace Vivyd.Spritesheets.ECS.Components;

public record SpritesheetAnimation(float Delay) : Component
{
    public float Delay = Delay;
    public float Elapsed = 0;
}