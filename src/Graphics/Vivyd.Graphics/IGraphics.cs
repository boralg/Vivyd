namespace Vivyd.Graphics;

/// <summary>
/// Represents a generic graphics interface for drawing operations.
/// </summary>
public interface IGraphics
{
    /// <summary>
    /// Sets the graphics pipeline for subsequent draw operations.
    /// </summary>
    /// <param name="pipeline">The graphics pipeline to set.</param>
    void SetPipeline(GraphicsPipeline pipeline);

    /// <summary>
    /// Executes a draw operation using the current pipeline settings.
    /// </summary>
    void Draw();

    /// <summary>
    /// Executes a draw operation starting from a specific vertex.
    /// </summary>
    /// <param name="start">The start vertex.</param>
    void Draw(int start);

    /// <summary>
    /// Executes a draw operation using a range of vertices.
    /// </summary>
    /// <param name="start">The start vertex.</param>
    /// <param name="count">The number of vertices to draw.</param>
    void Draw(int start, int count);

    /// <summary>
    /// Executes an indexed draw operation using the current pipeline settings.
    /// </summary>
    void DrawIndexed();

    /// <summary>
    /// Executes an indexed draw operation starting from specific indices and vertices.
    /// </summary>
    /// <param name="indexStart">The start index.</param>
    /// <param name="vertexStart">The start vertex.</param>
    void DrawIndexed(int indexStart, int vertexStart);

    /// <summary>
    /// Executes an indexed draw operation using a range of indices and vertices.
    /// </summary>
    /// <param name="indexStart">The start index.</param>
    /// <param name="indexCount">The number of indices to draw.</param>
    /// <param name="vertexStart">The start vertex.</param>
    void DrawIndexed(int indexStart, int indexCount, int vertexStart);

    /// <summary>
    /// Clears the render target to the specified color.
    /// </summary>
    /// <param name="color">The color to clear the render target to.</param>
    void Clear(Color color);

    /// <summary>
    /// Sets the render target for subsequent draw operations.
    /// </summary>
    /// <param name="renderTarget">The render target to set.</param>
    void SetRenderTarget(IRenderTarget renderTarget);
}