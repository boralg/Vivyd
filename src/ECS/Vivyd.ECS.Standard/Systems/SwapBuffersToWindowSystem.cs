using Vivyd.ECS.Systems;
using Vivyd.Windowing;

namespace Vivyd.ECS.Standard.Systems;

/// <summary>
/// System responsible for swapping buffers to the window in order to display the rendered image to the screen.
/// </summary>
public class SwapBuffersToWindowSystem : EntitySystem
{
    public override void Execute()
    {
        Services.Get<IWindow>().SwapChain.SwapBuffers();
    }
}