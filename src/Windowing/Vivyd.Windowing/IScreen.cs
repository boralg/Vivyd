namespace Vivyd.Windowing;

/// <summary>
/// Represents a screen in a graphical application.
/// </summary>
public interface IScreen
{
    /// <summary>
    /// The width of the screen.
    /// </summary>
    int Width { get; }

    /// <summary>
    /// The height of the screen.
    /// </summary>
    int Height { get; }
}