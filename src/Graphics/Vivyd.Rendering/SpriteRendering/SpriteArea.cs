namespace Vivyd.Rendering.SpriteRendering;

/// <summary>
/// Represents the area in which to render a SpriteTexture.
/// </summary>
public record struct SpriteArea
{
    /// <summary>
    /// The target rectangle onto which the rendered texture is mapped.
    /// </summary>
    public required RectangleF Target;

    /// <summary>
    /// The rotation angle, in radians, to be applied to the sprite texture.
    /// </summary>
    public float Rotation;

    /// <summary>
    /// The pivot point, in normalized coordinates of the target rectangle, around which the sprite texture will be rotated.
    /// </summary>
    public Vector2 RotationPivot;
}