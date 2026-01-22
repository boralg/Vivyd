namespace Vivyd.Loops;

/// <summary>
/// Represents a headless frame source for controlling the app loop without a visible window.
/// </summary>
public class HeadlessFrameSource : IFrameSource
{
    public bool IsRunning { get; private set; }

    /// <summary>
    /// Initializes a new HeadlessFrameSource.
    /// </summary>
    public HeadlessFrameSource()
    {
        IsRunning = true;
    }

    /// <summary>
    /// Stops the headless frame source.
    /// </summary>
    public void Stop() => IsRunning = false;

    /// <summary>
    /// Advances to the next frame if the headless frame source is running.
    /// </summary>
    /// <returns>True if the frame source is running, false otherwise.</returns>
    public bool NextFrame() => IsRunning;
}