using Vivyd.Rendering;
using Vivyd.Windowing;

namespace Vivyd.ECS.Standard;

/// <summary>
/// Represents a 2-dimensional camera component with a viewport width and height.
/// </summary>
public record Camera(float Width, float Height) : Component
{
    public float Width = Width;
    public float Height = Height;
    public HashSet<ILayer> VisibleLayers = new();

    public static Vector2 ScreenToWorld(Camera camera, Transform cameraTransform, ViewportBounds viewportBounds, IWindow window, Vector2 screenPosition)
    {
        Vector2 cameraViewPosition = new(
            MathUtil.Map(screenPosition.X, viewportBounds.Rectangle.Left, 0,
                viewportBounds.Rectangle.Right, camera.Width),
            MathUtil.Map(screenPosition.Y, viewportBounds.Rectangle.Top * window.Height, 0,
                viewportBounds.Rectangle.Bottom * window.Height, camera.Height));

        return cameraViewPosition + cameraTransform.Position;
    }
}

/// <summary>
/// Represents a 2-dimensional camera display component with the desired resolution of a specific <see cref="Standard.Camera"/> (in screen dimensions).
/// </summary>
public record CameraDisplay(Entity Camera, int ResolutionWidth, int ResolutionHeight) : Component
{
    /// <summary>
    /// The camera entity associated with this display.
    /// </summary>
    public Entity Camera = Camera;

    /// <summary>
    /// The desired resolution width.
    /// </summary>
    public int ResolutionWidth = ResolutionWidth;

    /// <summary>
    /// The desired resolution height.
    /// </summary>
    public int ResolutionHeight = ResolutionHeight;
}

/// <summary>
/// Represents a component, that marks a <see cref="CameraDisplay"/> entity to have its resolution always be equal to the active <see cref="IWindow"/>'s resolution.
/// </summary>
public record WindowSizedResolution : Component;

/// <summary>
/// Represents a component, that marks a <see cref="CameraDisplay"/> entity to have its bounds always keep their current aspect ratio on automatic resizes.
/// </summary>
public record PreserveAspectRatio : Component;

/// <summary>
/// Represents the bounds of a <see cref="CameraDisplay"/> in normalized window coordinates.
/// </summary>
public record ViewportBounds(RectangleF Rectangle) : Component
{
    /// <summary>
    /// The rectangle defining the region of the <see cref="IWindow"/> to render the camera display to.
    /// </summary>
    public RectangleF Rectangle = Rectangle;
}

/// <summary>
/// Represents a component that has information to map a <see cref="CameraDisplay"/>'s window coordinates (expressed by a <see cref="ViewportBounds"/>) to world coordinates.
/// </summary>
public record DisplayToWorld : Component
{
    public (float left, float right, float top, float bottom) boundsData;
    public (float width, float height) cameraSize;
    public Matrix4 cameraTransformInverse;

    /// <summary>
    /// Maps the given position in camera display space to a position in world space.
    /// </summary>
    /// <param name="displayPosition">The position in camera display space (normalized window coordinates).</param>
    /// <returns>A Vector2 representing the world position.</returns>
    public Vector2 Map(Vector2 displayPosition)
    {
        Vector2 cameraViewPosition = new(
            MathUtil.Map(displayPosition.X, boundsData.left, 0, boundsData.right, cameraSize.width),
            MathUtil.Map(displayPosition.Y, boundsData.top, 0, boundsData.bottom, cameraSize.height));

        var transformed = Vector2.Transform(cameraViewPosition, cameraTransformInverse);
        return new(transformed.X, transformed.Y);
    }
}