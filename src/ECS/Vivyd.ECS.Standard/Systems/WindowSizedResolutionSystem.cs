using Vivyd.ECS.Systems;
using Vivyd.Windowing;

namespace Vivyd.ECS.Standard.Systems;

/// <summary>
/// System responsible for updating the resolution of the camera displays to be equal to that of the window's.
/// </summary>
public class WindowSizedResolutionSystem : EntitySystem
{
    View view = ViewEntities.All.With<ViewportBounds, CameraDisplay, WindowSizedResolution>().Create();

    public override void Execute()
    {
        var window = Services.Get<IWindow>();
        var entities = GetEntities(view);

        if (window.Width <= 0 || window.Height <= 0) return;

        foreach (var entity in entities)
        {
            var (bounds, display) = entity.Get<ViewportBounds, CameraDisplay>();

            display.ResolutionWidth = (int)(bounds.Rectangle.Width * window.Width);
            display.ResolutionHeight = (int)(bounds.Rectangle.Height * window.Height);
        }
    }
}
