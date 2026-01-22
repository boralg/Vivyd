namespace Vivyd.Loops;

/// <summary>
/// Represents a variable loop where update and draw actions are called at variable intervals based on frame duration.
/// </summary>
public class VariableLoop : AppLoop
{
    /// <summary>
    /// The action to perform on update.
    /// </summary>
    protected Action<Time> Update { get; }

    /// <summary>
    /// The action to perform on draw.
    /// </summary>
    protected Action<Time> Draw { get; }
    TimeSpan timeAtLastFrame;

    /// <summary>
    /// Initializes a new instance of the VariableLoop class with the specified update and draw actions.
    /// </summary>
    /// <param name="update">The update action to be called on each frame update.</param>
    /// <param name="draw">The draw action to be called on each frame draw.</param>
    public VariableLoop(Action<Time> update, Action<Time> draw)
    {
        Update = update;
        Draw = draw;
    }

    /// <summary>
    /// Called on each frame of the variable timestep application loop, at variable intervals based on frame duration
    /// </summary>
    protected override void OnFrame()
    {
        var frameStart = Now;

        Time time = new((float)(frameStart - timeAtLastFrame).TotalSeconds, (float)frameStart.TotalSeconds);

        Update(time);

        //there is no delta time to process in draw, as it had all been processed in update
        Draw(time with { DeltaTime = 0 });

        timeAtLastFrame = frameStart;
    }
}