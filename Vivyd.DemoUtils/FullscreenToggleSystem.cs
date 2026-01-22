
using Vivyd.ECS.Systems;
using Vivyd.Inputs.Keyboards;
using Vivyd.Windowing;

namespace Vivyd.DemoUtils;

public class FullscreenToggleSystem : EntitySystem
{
    public override void Execute()
    {
        if (Services.Get<IKeyboard>().IsPressed(Key.F11))
        {
            var window = Services.Get<IWindow>();
            window.IsFullscreen = !window.IsFullscreen;
        }
    }
}
