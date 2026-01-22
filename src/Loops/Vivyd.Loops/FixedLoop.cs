namespace Vivyd.Loops;

/// <summary>
/// Represents a fixed timestep application loop.
/// </summary>
public class FixedLoop : AppLoop
{
    /// <summary>
    /// The action to perform on update.
    /// </summary>
    protected Action<Time> Update { get; }

    /// <summary>
    /// The action to perform on draw.
    /// </summary>
    protected Action<Time> Draw { get; }

    readonly TimeSpan delay;

    int frameCount;

    /// <summary>
    /// Initializes a new instance of the FixedLoop class with the specified update, draw actions, and target frame rate.
    /// </summary>
    /// <param name="update">The update action to be called on each frame update.</param>
    /// <param name="draw">The draw action to be called on each frame draw.</param>
    /// <param name="targetFramerate">The target frame rate for the fixed loop.</param>
    public FixedLoop(Action<Time> update, Action<Time> draw, double targetFramerate)
    {
        Update = update;
        Draw = draw;

        delay = TimeSpan.FromSeconds(1 / targetFramerate);
    }


    /// <summary>
    /// Called on each frame of the fixed timestep application loop, on regular intervals.
    /// </summary>
    protected override void OnFrame()
    {
        Time time = new((float)delay.TotalSeconds, frameCount++ * (float)delay.TotalSeconds);

        Update(time);

        // there is no delta time to process in draw, as it had all been processed in update
        Draw(time with { DeltaTime = 0 });

        var nextFrame = TimeSpan.FromSeconds(frameCount * (float)delay.TotalSeconds);
        while (Now < nextFrame) Thread.Sleep(0);
    }
}
