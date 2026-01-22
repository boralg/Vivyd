namespace Vivyd.Inputs.Mice;

/// <summary>
/// Represents the base record for mouse actions.
/// </summary>
public abstract record MouseAction;

/// <summary>
/// Represents a mouse button press action.
/// </summary>
public record ButtonPressAction(Button Button) : MouseAction;

/// <summary>
/// Represents a mouse button release action.
/// </summary>
public record ButtonReleaseAction(Button Button) : MouseAction;

/// <summary>
/// Represents a mouse movement action.
/// </summary>
public record MouseMoveAction(Vector2 Delta) : MouseAction;

/// <summary>
/// Represents a mouse wheel scroll action.
/// </summary>
public record MouseScrollAction(float Delta) : MouseAction;