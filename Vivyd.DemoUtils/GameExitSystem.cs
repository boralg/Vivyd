using Vivyd.ECS.Systems;
using Vivyd.Inputs.Keyboards;

namespace Vivyd.DemoUtils;

public class GameExitSystem : EntitySystem
{
    public override void Execute()
    {
        if (!Services.Get<IKeyboard>().IsPressed(Key.Escape)) return;
        Services.Get<IApp>().Close();
    }
}