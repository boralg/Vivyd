using Vivyd.ECS.Systems;
using Vivyd.Graphics;
using Vivyd.Windowing;

namespace Vivyd.ECS.Standard.Systems;

/// <summary>
/// System responsible for clearing the camera displays with a specified color.
/// </summary>
public class ScreenClearSystem : EntitySystem
{
    View clearView = ViewEntities.All.With<ClearColor>().Only().Create();

    public override void Execute()
    {
        var graphics = Services.Get<IGraphics>();
        var window = Services.Get<IWindow>();

        foreach (var entity in GetEntities(clearView))
        {
            graphics.SetRenderTarget(window.SwapChain.BackBuffer);
            graphics.Clear(entity.Get<ClearColor>().Color);
        }
    }
}