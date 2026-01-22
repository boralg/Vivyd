using System.Diagnostics;

namespace Vivyd.Loops;

/// <summary>
/// Represents the base for an application loop.
/// </summary>
public abstract class AppLoop
{
    /// <summary>
    /// Gets the Stopwatch used for tracking elapsed time.
    /// </summary>
    protected Stopwatch Timer { get; init; }

    /// <summary>
    /// Gets the current elapsed time.
    /// </summary>
    protected TimeSpan Now => Timer.Elapsed;

    protected AppLoop()
    {
        Timer = new();
    }

    /// <summary>
    /// Runs the application loop using the specified frame source.
    /// </summary>
    /// <param name="frameSource">The frame source to use for advancing frames.</param>
    public void Run(IFrameSource frameSource)
    {
        Timer.Start();

        while (frameSource.NextFrame())
            OnFrame();

        Timer.Stop();
    }

    /// <summary>
    /// Called on each frame of the application loop.
    /// </summary>
    protected abstract void OnFrame();
}