using Vivyd.ECS.Systems;
using Vivyd.Windowing;

namespace Vivyd.ECS.Standard.Systems;

/// <summary>
/// System responsible for updating the DisplayToWorld components with the appropriate data.
/// </summary>
public class DisplayToWorldSystem : EntitySystem
{
    View view = ViewEntities.All.With<ViewportBounds, CameraDisplay, DisplayToWorld>().Create();

    public override void Execute()
    {
        var entities = GetEntities(view);
        var window = Services.Get<IWindow>();

        foreach (var entity in entities)
        {
            var displayToWorld = entity.Get<DisplayToWorld>();
            var bounds = entity.Get<ViewportBounds>().Rectangle;
            var (camTransform, cam) = entity.Get<CameraDisplay>().Camera.Query<Transform, Camera>();

            displayToWorld.boundsData = (bounds.Left, bounds.Right, bounds.Top, bounds.Bottom);
            displayToWorld.cameraSize = (cam!.Width, cam.Height);
            displayToWorld.cameraTransformInverse =
                Matrix4.Invert(Matrix4.Translation(new Vector2(cam.Width, cam.Height) / 2) *
                               Matrix4.RotationZ(-camTransform!.Rotation) *
                               Matrix4.Translation(-camTransform.Position) *
                               Matrix4.Scaling(camTransform.Scale));
        }
    }
}