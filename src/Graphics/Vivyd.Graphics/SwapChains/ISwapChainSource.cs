namespace Vivyd.Graphics.SwapChains;

/// <summary>
/// Provides a method to create a swap chain for a specified window.
/// </summary>
public interface ISwapChainSource
{
    /// <summary>
    /// Creates a swap chain for the specified window handle, width, and height.
    /// </summary>
    ISwapChain CreateSwapChain(nint windowHandle, int width, int height);
}