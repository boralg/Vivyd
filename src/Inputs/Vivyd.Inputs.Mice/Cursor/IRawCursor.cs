namespace Vivyd.Inputs.Mice;

/// <summary>
/// Represents a raw cursor input system.
/// </summary>
public interface IRawCursor
{
    /// <summary>
    /// The cursor's position in screen coordinates.
    /// </summary>
    Int2 Position { get; set; }

    /// <summary>
    /// Occurs when the cursor has moved.
    /// </summary>
    event Action<Int2> Moved;

    /// <summary>
    /// The visibility of the cursor.
    /// </summary>
    bool IsVisible { get; set; }
}