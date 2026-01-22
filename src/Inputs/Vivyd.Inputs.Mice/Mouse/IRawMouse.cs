namespace Vivyd.Inputs.Mice;

/// <summary>
/// Represents a raw mouse input system.
/// </summary>
public interface IRawMouse
{
    /// <summary>
    /// Occurs when a mouse button's state has changed.
    /// </summary>
    event Action<Button, bool> ButtonChanged;

    /// <summary>
    /// Occurs when the mouse has moved.
    /// </summary>
    event Action<Int2> Moved;

    /// <summary>
    /// Occurs when the mouse wheel has been scrolled.
    /// </summary>
    event Action<int> Scrolled;
}