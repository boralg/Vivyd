namespace Vivyd.Inputs;

/// <summary>
/// Represents the main input system for handling buffered inputs.
/// </summary>
public class Input : IInput
{
    List<IBufferedInput> bufferedInputs;

    public Input()
    {
        bufferedInputs = new();
    }

    /// <summary>
    /// Adds a buffered input to the input system.
    /// </summary>
    public IInput Add(IBufferedInput bufferedInput)
    {
        bufferedInputs.Add(bufferedInput);
        return this;
    }

    /// <summary>
    /// Updates all buffered inputs in the input system.
    /// </summary>
    public void Update()
    {
        foreach (var input in bufferedInputs)
            input.Update();
    }
}