namespace Vivyd.Loops;

/// <summary>
/// Represents a frame source that frames can be requested from.
/// </summary>
public interface IFrameSource
{
    /// <summary>
    /// Request the next frame from the frame source.
    /// </summary>
    /// <returns>True if the frame source can continue, false otherwise.</returns>
    bool NextFrame();
}