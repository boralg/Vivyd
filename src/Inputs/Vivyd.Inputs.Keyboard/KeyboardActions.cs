namespace Vivyd.Inputs.Keyboards;

/// <summary>
/// Represents the base record for keyboard actions.
/// </summary>
public abstract record KeyboardAction;

/// <summary>
/// Represents a key press action.
/// </summary>
public record KeyPressAction(Key Key) : KeyboardAction;

/// <summary>
/// Represents a key release action.
/// </summary>
public record KeyReleaseAction(Key Key) : KeyboardAction;