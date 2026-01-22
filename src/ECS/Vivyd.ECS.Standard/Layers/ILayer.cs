namespace Vivyd.Rendering;

/// <summary>
/// Represents a layer to customize the draw order of drawable entities.
/// </summary>
public interface ILayer : IAssetId<int>
{
    /// <summary>
    /// The name of the layer.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// The index of the layer.
    /// </summary>
    int Index { get; }
}