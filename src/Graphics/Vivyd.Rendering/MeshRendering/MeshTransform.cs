namespace Vivyd.Rendering.MeshRendering;

/// <summary>
/// Represents the 2-dimensional transform for a mesh, including position, pivot, scale, and rotation.
/// </summary>
public record struct MeshTransform()
{
    /// <summary>
    /// The position of the mesh.
    /// </summary>
    public required Vector2 Position;

    /// <summary>
    /// The pivot point in absolute world coordinates.
    /// </summary>
    public Vector2 Pivot;

    /// <summary>
    /// The scale factor for the mesh.
    /// </summary>
    public Vector2 Scale = Vector2.One;

    /// <summary>
    /// The rotation angle in radians, applied around the pivot.
    /// </summary>
    public float Rotation;
}