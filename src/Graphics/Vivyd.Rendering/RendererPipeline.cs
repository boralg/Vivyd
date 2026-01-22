using Vivyd.Graphics;

namespace Vivyd.Rendering;

/// <summary>
/// Represents the blending settings for a RendererPipeline.
/// </summary>
public record RendererBlending(Blending? Blending)
{
    /// <summary>
    /// The Blending settings for the RendererPipeline.
    /// </summary>
    public Blending? Blending { get; set; } = Blending;
}

/// <summary>
/// Represents a graphics pipeline state used by a Renderer.
/// </summary>
public record RendererPipeline(Matrix4 Transform, Rasterizer Rasterizer, Blending? Blending, IRenderTarget RenderTarget) : AssetIdRecord
{
    /// <summary>
    /// The transformation matrix for the RendererPipeline.
    /// </summary>
    public Matrix4 Transform { get; set; } = Transform;

    /// <summary>
    /// The Rasterizer settings for the RendererPipeline.
    /// </summary>
    public Rasterizer Rasterizer = Rasterizer;

    /// <summary>
    /// The Blending settings for the RendererPipeline.
    /// </summary>
    public Blending? Blending = Blending;

    /// <summary>
    /// The RenderTarget for the RendererPipeline.
    /// </summary>
    public IRenderTarget RenderTarget { get; set; } = RenderTarget;
}