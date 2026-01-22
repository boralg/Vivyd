using Vivyd.ECS.Systems;
using Vivyd.Inputs.Mice;

namespace Vivyd.Spaceship;

public class CursorHideSystem : EntitySystem
{
    public override void Execute()
    {
        Services.Get<ICursor>().IsVisible = false;
    }
}