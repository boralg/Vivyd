using Vivyd.ECS;
using Vivyd.ECS.Systems;

namespace Vivyd.Spaceship;

public class ClearCrosshairSystem : EntitySystem
{
    With<Crosshair> crosshair = new();
    public override void Execute()
    {
        foreach (var e in GetEntities(crosshair))
            e.Destroy();
    }
}