using System.Runtime.InteropServices;

namespace Vivyd.Graphics;


/// <summary>
/// Represents a vertex with a 2D position and texture coordinates.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct VertexPositionTexcoord
{
    /// <summary>
    /// The position of the vertex in 2D space.
    /// </summary>
    public Vector2 position;

    /// <summary>
    /// The texture coordinates of the vertex.
    /// </summary>
    public Vector2 texcoord;

    /// <summary>
    /// Creates a new VertexPositionTexcoord with the specified position and texture coordinates.
    /// </summary>
    /// <param name="position">The position of the vertex in 2D space.</param>
    /// <param name="texcoord">The texture coordinates of the vertex.</param>
    public VertexPositionTexcoord(Vector2 position, Vector2 texcoord)
    {
        this.position = position;
        this.texcoord = texcoord;
    }
}