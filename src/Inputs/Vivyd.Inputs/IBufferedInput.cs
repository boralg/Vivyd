namespace Vivyd.Inputs;

/// <summary>
/// Represents a buffered input system.
/// </summary>
public interface IBufferedInput
{
    /// <summary>
    /// Updates the buffered input by collecting any new inputs and appending them to an internal buffer.
    /// </summary>
    void Update();
}