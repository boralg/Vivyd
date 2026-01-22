namespace Vivyd.Inputs.Keyboards;

/// <summary>
/// Represents a keyboard input system.
/// </summary>
public interface IKeyboard
{
    /// <summary>
    /// A read-only span of keyboard actions.
    /// </summary>
    ReadOnlySpan<KeyboardAction> Actions { get; }

    /// <summary>
    /// Occurs when a key is pressed.
    /// </summary>
    event Action<Key> KeyPressed;

    /// <summary>
    /// Occurs when a key is released.
    /// </summary>
    event Action<Key> KeyReleased;

    /// <summary>
    /// Checks if a key is currently held down.
    /// </summary>
    bool IsDown(Key key);

    /// <summary>
    /// Checks if a key was just pressed.
    /// </summary>
    bool IsPressed(Key key);

    /// <summary>
    /// Checks if a key was just released.
    /// </summary>
    bool IsReleased(Key key);
}