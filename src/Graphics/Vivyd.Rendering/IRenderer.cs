namespace Vivyd.Rendering;

/// <summary>
/// Represents a Renderer to group multiple elementary rendering commands together into render passes.
/// </summary>
public interface IRenderer
{
    /// <summary>
    /// The RendererPipeline associated with this Renderer.
    /// </summary>
    RendererPipeline Pipeline { get; set; }

    /// <summary>
    /// Displays the rendered content in the current pass.
    /// </summary>
    void Display();
}

/// <inheritdoc/>
public interface IRenderer<TSelf> : IRenderer where TSelf : IRenderer
{
    /// <summary>
    /// Performs the provided rendering operations in a single pass.
    /// </summary>
    /// <param name="drawAction">The draw action to be performed by the renderer.</param>
    void Pass(Action<TSelf> drawAction);
}