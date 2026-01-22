using Vivyd.ECS;
using Vivyd.ECS.Standard;
using Vivyd.ECS.Systems;
using Vivyd.Inputs.Mice;

namespace Vivyd.Spaceship;

public record MouseController : Component;

public class MouseControllerSystem : EntitySystem
{
    With<Transform, MouseController> mouseController = new();
    View camera = ViewEntities.All.With<DisplayToWorld>().TaggedWith("playerCamera").Create();

    public override void Execute()
    {
        var toWorld = GetEntities(camera)[0].Get<DisplayToWorld>();

        foreach (var e in GetEntities(mouseController))
        {
            e.Get<Transform>().Position = toWorld.Map(Services.Get<ICursor>().Position);
        }
    }
}