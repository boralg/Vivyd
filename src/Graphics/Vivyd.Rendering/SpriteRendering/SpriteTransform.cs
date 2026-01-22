namespace Vivyd.Rendering.SpriteRendering;

/// <summary>
/// Represents the transformation to apply to a sprite texture when rendering.
/// </summary>
public record struct SpriteTransform()
{
    /// <summary>
    /// The position of the sprite texture to be rendered at.
    /// </summary>
    public required Vector2 Position;

    /// <summary>
    /// The pivot point (in normalized coordinates of the texture's rectangle) which is going to be rendered at the specified position.
    /// </summary>
    public Vector2 Pivot;

    /// <summary>
    /// The scaling factor to apply to the sprite texture.
    /// </summary>
    public Vector2 Scale = Vector2.One;

    /// <summary>
    /// The rotation angle, in radians, to be applied to the sprite texture, around the pivot.
    /// </summary>
    public float Rotation;
}
