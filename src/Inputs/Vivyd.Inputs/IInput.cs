namespace Vivyd.Inputs;

/// <summary>
/// Represents an input system that includes buffered inputs.
/// </summary>
public interface IInput : IBufferedInput
{
    /// <summary>
    /// Adds a buffered input to the input system.
    /// </summary>
    IInput Add(IBufferedInput bufferedInput);
}