using Vivyd.Graphics;

namespace Vivyd.Rendering;

/// <summary>
/// Represents a Renderer to group multiple elementary rendering commands together into render passes.
/// </summary>
/// <typeparam name="TSelf">The type of the implementing Renderer, which must also be an IRenderer.</typeparam>
public abstract partial class Renderer<TSelf> : IRenderer<TSelf> where TSelf : IRenderer
{
    protected RendererPipeline pipeline;

    /// <inheritdoc/>
    public RendererPipeline Pipeline
    {
        get => pipeline;
        set
        {
            Display();
            SetPipeline(value);
        }
    }

    protected Renderer(RendererPipeline pipeline)
    {
        this.pipeline = pipeline;
    }

    /// <summary>
    /// Sets the transformation matrix to be used in the current, and upcoming passes.
    /// </summary>
    /// <param name="transform">The transformation matrix to set.</param>
    protected abstract void SetTransform(in Matrix4 transform);

    /// <summary>
    /// Sets the render target to be used in the current, and upcoming passes.
    /// </summary>
    /// <param name="renderTarget">The render target to set.</param>
    protected abstract void SetRenderTarget(IRenderTarget renderTarget);

    /// <summary>
    /// Sets the pipeline to be used in the current, and upcoming passes.
    /// </summary>
    /// <param name="pipeline">The RendererPipeline to set.</param>
    protected abstract void SetPipelineState(RendererPipeline pipeline);

    /// <inheritdoc/>
    public abstract void Display();

    /// <inheritdoc/>
    public abstract void Pass(Action<TSelf> drawAction);

    /// <summary>
    /// Sets the new RendererPipeline and updates the Renderer state accordingly.
    /// </summary>
    /// <param name="newPipeline">The new RendererPipeline to set.</param>
    void SetPipeline(RendererPipeline newPipeline)
    {
        SetTransform(newPipeline.Transform);
        if (newPipeline.RenderTarget is not null)
            SetRenderTarget(newPipeline.RenderTarget);

        SetPipelineState(pipeline);

        this.pipeline = newPipeline;
    }
}
