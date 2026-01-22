namespace Vivyd.Graphics.SwapChains;

/// <summary>
/// Represents a swap chain that manages a sequence of render targets for displaying rendered content.
/// </summary>
public interface ISwapChain
{
    /// <summary>
    /// The render target back buffer.
    /// </summary>
    IRenderTarget BackBuffer { get; }

    /// <summary>
    /// The fullscreen state of the swap chain.
    /// </summary>
    bool IsFullscreen { get; set; }

    /// <summary>
    /// Swaps the front and back buffers.
    /// </summary>
    void SwapBuffers();

    /// <summary>
    /// Resizes the swap chain to the specified width and height.
    /// </summary>
    void Resize(int width, int height);
}