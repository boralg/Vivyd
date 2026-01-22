using System.Runtime.InteropServices;

namespace Vivyd.Graphics;

/// <summary>
/// Represents a vertex with a 2D position.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct VertexPosition
{
    /// <summary>
    /// The position of the vertex in 2D space.
    /// </summary>
    public Vector2 position;

    /// <summary>
    /// Creates a new VertexPosition with the specified position.
    /// </summary>
    /// <param name="position">The position of the vertex in 2D space.</param>
    public VertexPosition(Vector2 position)
    {
        this.position = position;
    }

    /// <summary>
    /// Creates a new VertexPosition with the specified position.
    /// </summary>
    /// <param name="x">The x-coordinate of the position.</param>
    /// <param name="y">The y-coordinate of the position.</param>
    public VertexPosition(float x, float y)
    {
        position = new(x, y);
    }

    /// <summary>
    /// Implicitly converts a Vector2 into a VertexPosition.
    /// </summary>
    /// <param name="vector">The Vector2 to convert.</param>
    /// <returns>A new VertexPosition with the specified position.</returns>
    public static implicit operator VertexPosition(Vector2 vector) => new(vector);
}