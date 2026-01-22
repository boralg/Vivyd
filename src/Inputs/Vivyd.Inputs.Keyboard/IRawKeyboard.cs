namespace Vivyd.Inputs.Keyboards;

/// <summary>
/// Represents a raw keyboard input system.
/// </summary>
public interface IRawKeyboard
{
    /// <summary>
    /// Occurs when a key's state has changed.
    /// </summary>
    event Action<Key, bool> KeyChanged;
}