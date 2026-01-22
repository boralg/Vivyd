using Vivyd.Graphics.SwapChains;

namespace Vivyd.Windowing;

/// <summary>
/// Represents a generic window for a graphical application.
/// </summary>
public interface IWindow
{
    /// <summary>
    /// The position of the window on the screen.
    /// </summary>
    Int2 Position { get; set; }

    /// <summary>
    /// The width of the window.
    /// </summary>
    int Width { get; }

    /// <summary>
    /// The height of the window.
    /// </summary>
    int Height { get; }

    /// <summary>
    /// Resizes the window to the specified width and height.
    /// </summary>
    /// <param name="width">The new width of the window.</param>
    /// <param name="height">The new height of the window.</param>
    void Resize(int width, int height);

    /// <summary>
    /// Value indicating whether the window is active.
    /// </summary>
    bool IsActive { get; set; }

    /// <summary>
    /// Value indicating whether the window is in fullscreen mode.
    /// </summary>
    bool IsFullscreen { get; set; }

    /// <summary>
    /// The title of the window.
    /// </summary>
    string Title { get; set; }

    /// <summary>
    /// Occurs when the size of the window changes.
    /// </summary>
    event Action<int, int> SizeChanged;

    /// <summary>
    /// Closes the window.
    /// </summary>
    void Close();

    /// <summary>
    /// Converts screen coordinates to client coordinates for the window.
    /// </summary>
    /// <param name="position">The screen coordinates to convert.</param>
    /// <returns>The converted client coordinates.</returns>
    Vector2 ScreenToClient(Vector2 position);

    /// <summary>
    /// Converts client coordinates to screen coordinates for the window.
    /// </summary>
    /// <param name="position">The client coordinates to convert.</param>
    /// <returns>The converted screen coordinates.</returns>
    Vector2 ClientToScreen(Vector2 position);

    /// <summary>
    /// The swap chain associated with the window.
    /// </summary>
    ISwapChain SwapChain { get; }
}