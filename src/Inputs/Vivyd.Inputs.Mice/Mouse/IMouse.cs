namespace Vivyd.Inputs.Mice;

/// <summary>
/// Represents a mouse input system.
/// </summary>
public interface IMouse
{
    /// <summary>
    /// A read-only span of mouse actions.
    /// </summary>
    ReadOnlySpan<MouseAction> Actions { get; }

    /// <summary>
    /// Occurs when a mouse button is pressed.
    /// </summary>
    event Action<Button> ButtonPressed;

    /// <summary>
    /// Occurs when a mouse button is released.
    /// </summary>
    event Action<Button> ButtonReleased;

    /// <summary>
    /// Occurs when the mouse has moved.
    /// </summary>
    event Action<Vector2> Moved;

    /// <summary>
    /// Occurs when the mouse wheel has been scrolled.
    /// </summary>
    event Action<float> Scrolled;

    /// <summary>
    /// Checks if a mouse button is currently held down.
    /// </summary>
    bool IsDown(Button button);

    /// <summary>
    /// Checks if a mouse button was just pressed.
    /// </summary>
    bool IsPressed(Button button);

    /// <summary>
    /// Checks if a mouse button was just released.
    /// </summary>
    bool IsReleased(Button button);

    /// <summary>
    /// The movement delta of the mouse since the last movement input.
    /// </summary>
    Vector2 MoveDelta { get; }

    /// <summary>
    /// The scroll delta of the mouse wheel since the last scroll input.
    /// </summary>
    float ScrollDelta { get; }
}