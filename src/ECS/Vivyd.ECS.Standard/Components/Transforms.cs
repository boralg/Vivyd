namespace Vivyd.ECS.Standard;

/// <summary>
/// Represents an abstract base class for transform components.
/// </summary>
public abstract record TransformComponent : Component;

/// <summary>
/// Represents a 2-dimensional transform component with position, rotation, and scale.
/// </summary>
public record Transform(Vector2 Position, float Rotation, Vector2 Scale) : TransformComponent
{
    /// <summary>
    /// The position of the entity.
    /// </summary>
    public Vector2 Position = Position;

    /// <summary>
    /// The rotation of the entity, in radians.
    /// </summary>
    public float Rotation = Rotation;

    /// <summary>
    /// The scale of the entity.
    /// </summary>
    public Vector2 Scale = Scale;

    public Transform(Vector2 position) : this(position, 0, Vector2.One)
    { }

    public Transform(Vector2 position, float rotation) : this(position, rotation, Vector2.One)
    { }
}

/// <summary>
/// Represents a 2-dimensional transform component defined as a rectangle in world space, with a rotation.
/// </summary>
public record RectangleTransform(RectangleF Rectangle, float Rotation) : TransformComponent
{
    /// <summary>
    /// The bounding rectangle of the entity in world coordinates.
    /// </summary>
    public RectangleF Rectangle = Rectangle;

    /// <summary>
    /// The rotation of the entity, in radians.
    /// </summary>
    public float Rotation = Rotation;

    public RectangleTransform(RectangleF Rectangle) : this(Rectangle, 0)
    { }
}