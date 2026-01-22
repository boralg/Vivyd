using Vivyd.ECS.Systems;
using Vivyd.Windowing;

namespace Vivyd.ECS.Standard.Systems;

/// <summary>
/// System responsible for preserving the aspect ratio of the camera displays.
/// </summary>
public class PreserveAspectRatioSystem : EntitySystem
{
    View view = ViewEntities.All.With<ViewportBounds, CameraDisplay, PreserveAspectRatio>().Create();

    public override void Execute()
    {
        var entities = GetEntities(view);
        var window = Services.Get<IWindow>();

        foreach (var entity in entities)
        {
            var (bounds, display) = entity.Get<ViewportBounds, CameraDisplay>();

            float targetWidth = window.Width;
            float targetHeight = window.Height;

            float aspectRatio = display.ResolutionWidth / (float)display.ResolutionHeight;

            float fillHeight = window.Width / aspectRatio;
            float fillWidth = window.Height * aspectRatio;

            //if the fill width doesnt fit in the output, go by the fill height (letterboxing on top and bottom)
            if (fillWidth > targetWidth)
            {
                float width = targetWidth;
                float height = fillHeight;

                bounds.Rectangle = new(0, (targetHeight - fillHeight) / 2 / window.Height,
                    width / window.Width, height / window.Height);
            }
            else //letterboxing on left and right
            {
                float width = fillWidth;
                float height = targetHeight;

                bounds.Rectangle = new((targetWidth - fillWidth) / 2 / window.Width, 0,
                    width / window.Width, height / window.Height);
            }
        }
    }
}