namespace Vivyd.Inputs.Mice;

/// <summary>
/// Represents the base record for cursor actions.
/// </summary>
public abstract record CursorAction;

/// <summary>
/// Represents a cursor movement action (in normalized window coordinates).
/// </summary>
public record CursorMoveAction(Vector2 Delta) : CursorAction;