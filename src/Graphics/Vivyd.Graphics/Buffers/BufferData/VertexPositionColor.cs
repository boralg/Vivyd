using System.Runtime.InteropServices;

namespace Vivyd.Graphics;

/// <summary>
/// Represents a vertex with a 2D position and color.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct VertexPositionColor
{
    /// <summary>
    /// The position of the vertex in 2D space.
    /// </summary>
    public Vector2 position;

    /// <summary>
    /// The color of the vertex.
    /// </summary>
    public Color color;

    /// <summary>
    /// Creates a new VertexPositionColor with the specified position and color.
    /// </summary>
    /// <param name="position">The position of the vertex in 2D space.</param>
    /// <param name="color">The color of the vertex.</param>
    public VertexPositionColor(Vector2 position, Color color)
    {
        this.position = position;
        this.color = color;
    }
}