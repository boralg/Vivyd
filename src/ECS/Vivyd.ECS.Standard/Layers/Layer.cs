namespace Vivyd.Rendering;

/// <inheritdoc cref="ILayer"/>
internal class Layer : ILayer
{
    public int Id { get; } = IAssetId.GetInt();

    protected LayerStack layerStack;

    public string Name { get; }

    public int Index { get; internal set; }

    internal Layer(LayerStack layerStack, string name)
    {
        this.layerStack = layerStack;
        Name = name;
    }
}