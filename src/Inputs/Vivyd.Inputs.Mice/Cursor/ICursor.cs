namespace Vivyd.Inputs.Mice;

/// <summary>
/// Represents a cursor input system.
/// </summary>
public interface ICursor
{
    /// <summary>
    /// A read-only span of cursor actions.
    /// </summary>
    ReadOnlySpan<CursorAction> Actions { get; }

    /// <summary>
    /// The cursor's position in normalized window coordinates.
    /// </summary>
    Vector2 Position { get; set; }

    /// <summary>
    /// Occurs when the cursor has moved.
    /// </summary>
    event Action<Vector2> Moved;

    /// <summary>
    /// The visibility of the cursor.
    /// </summary>
    bool IsVisible { get; set; }

    /// <summary>
    /// The movement delta of the cursor since the last movement input.
    /// </summary>
    Vector2 MoveDelta { get; }
}