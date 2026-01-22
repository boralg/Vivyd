namespace Vivyd.Graphics;

/// <summary>
/// Represents a graphics pipeline configuration for rendering.
/// </summary>
public record GraphicsPipeline(
    PrimitiveType PrimitiveType,
    IVertexBuffer? VertexBuffer,
    IIndexBuffer? IndexBuffer,
    IVertexShader VertexShader,
    Rasterizer Rasterizer,
    IFragmentShader FragmentShader,
    Blending? Blending) : AssetIdRecord
{
    /// <summary>
    /// The blending configuration for the pipeline.
    /// </summary>
    public Blending? Blending { get; set; } = Blending;
}