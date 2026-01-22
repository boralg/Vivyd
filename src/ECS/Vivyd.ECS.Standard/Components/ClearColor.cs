namespace Vivyd.ECS.Standard;

/// <summary>
/// Represents a component that defines a clear color for a <see cref="CameraDisplay"/>.
/// </summary>
public record ClearColor(Color Color) : Component
{
    /// <summary>
    /// The color used to clear the background of the <see cref="CameraDisplay"/>.
    /// </summary>
    public Color Color = Color;
}