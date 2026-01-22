namespace Vivyd.Rendering;

/// <summary>
/// Represents the stack of all layers in a world.
/// </summary>
public interface ILayerStack : IEnumerable<ILayer>
{
    /// <summary>
    /// The number of layers in the stack.
    /// </summary>
    int Count { get; }

    /// <summary>
    /// Retrieves a layer by its name.
    /// </summary>
    ILayer Get(string name);

    /// <summary>
    /// Determines if a layer with the specified name exists in the stack.
    /// </summary>
    bool Has(string name);

    /// <summary>
    /// The topmost layer in the stack.
    /// </summary>
    ILayer Top { get; }

    /// <summary>
    /// The bottommost layer in the stack.
    /// </summary>
    ILayer Bottom { get; }

    /// <summary>
    /// Adds a new layer with the specified name to the stack.
    /// </summary>
    ILayer Add(string name);

    /// <summary>
    /// Removes a layer with the specified name from the stack.
    /// </summary>
    void Remove(string name);

    /// <summary>
    /// Removes a layer from the stack.
    /// </summary>
    void Remove(ILayer layer);

    /// <summary>
    /// Clears all layers from the stack.
    /// </summary>
    void Clear();

    /// <summary>
    /// Finds the index of a layer with the specified name.
    /// </summary>
    int IndexOf(string name);

    /// <summary>
    /// Finds the index of a layer.
    /// </summary>
    int IndexOf(ILayer layer);

    /// <summary>
    /// Moves a layer to a new index in the stack.
    /// </summary>
    void Move(ILayer layer, int toIndex);

    /// <summary>
    /// Moves a layer from one index to another in the stack.
    /// </summary>
    void Move(int from, int toIndex);
}