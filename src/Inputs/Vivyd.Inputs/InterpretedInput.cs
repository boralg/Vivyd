namespace Vivyd.Inputs;

/// <summary>
/// Represents the base class for an input system interpreted from raw buffered input.
/// </summary>
public abstract class InterpretedInput<T> : IBufferedInput where T : class, IBufferedInput
{
    protected T RawInput { get; }

    protected InterpretedInput(T rawInput)
    {
        RawInput = rawInput;
    }

    /// <summary>
    /// Flushes the raw input buffer.
    /// </summary>
    protected abstract void Flush();

    /// <summary>
    /// Emits events based on the interpreted input buffer.
    /// </summary>
    protected abstract void EmitEvents();

    /// <summary>
    /// Updates the interpreted input by flushing the buffer, collecting new raw input, and emitting events based on the new inputs.
    /// </summary>
    public void Update()
    {
        Flush();
        RawInput.Update();
        EmitEvents();
    }
}