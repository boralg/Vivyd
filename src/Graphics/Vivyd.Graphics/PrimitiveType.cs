namespace Vivyd.Graphics;


/// <summary>
/// Specifies the type of graphics primitive to render.
/// </summary>
public enum PrimitiveType
{
    /// <summary>
    /// Each vertex represents a single point.
    /// </summary>
    PointList,

    /// <summary>
    /// Each pair of vertices represents a line segment. If the number of vertices is odd, the last vertex is ignored.
    /// </summary>
    LineList,

    /// <summary>
    /// Each vertex represents a point on a line segment. The first vertex is the start of the line, and each subsequent vertex is the end of the line segment and the start of a new one.
    /// </summary>
    LineStrip,

    /// <summary>
    /// Each triplet of vertices represents a triangle.
    /// </summary>
    TriangleList,

    /// <summary>
    /// Each vertex after the first two represents a point on a triangle. The first two vertices define the first triangle, and each subsequent vertex defines a new triangle.
    /// </summary>
    TriangeStrip
}