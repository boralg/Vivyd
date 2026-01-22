namespace Vivyd.Graphics;

/// <summary>
/// Specifies whether to cull or keep the front or back faces of graphics primitives during rasterization.
/// </summary>
public enum CullMode
{
    /// <summary>
    /// Do not cull any faces.
    /// </summary>
    None,

    /// <summary>
    /// Cull the back faces of primitives.
    /// </summary>
    Back,

    /// <summary>
    /// Cull the front faces of primitives.
    /// </summary>
    Front
}

/// <summary>
/// Specifies whether to render a graphics primitive as a solid or wireframe shape.
/// </summary>
public enum FillMode
{
    /// <summary>
    /// Render the primitive as a solid shape.
    /// </summary>
    Solid,

    /// <summary>
    /// Render the primitive as a wireframe shape.
    /// </summary>
    Wireframe
}

/// <summary>
/// Represents a rasterizer state, which determines how graphics primitives are rasterized.
/// </summary>
public record Rasterizer(
    CullMode CullMode = CullMode.None,
    FillMode FillMode = FillMode.Solid,
    bool IsFrontCounterClockwise = true,
    Rectangle? ScissorRectangle = null
) : AssetIdRecord
{
    /// <summary>
    /// The rectangle defining the scissor region. Portions of the primitive outside the scissor rectangle are clipped.
    /// </summary>
    public Rectangle? ScissorRectangle { get; set; } = ScissorRectangle;
}