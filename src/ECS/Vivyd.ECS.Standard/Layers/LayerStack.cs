using System.Collections;

namespace Vivyd.Rendering;

/// <inheritdoc cref="ILayerStack"/>
public class LayerStack : ILayerStack
{
    readonly List<Layer> layers;

    public LayerStack()
    {
        layers = new();
    }

    public ILayer Get(string name) =>
        layers.FirstOrDefault(l => l.Name == name) ??
        throw new ArgumentException($"No layer exists with name '{name}'.", nameof(name));

    public bool Has(string name) => layers.Any(l => l.Name == name);

    public ILayer Top => layers.Any() ? layers[^1] : throw new InvalidOperationException("Layer stack is empty.");
    public ILayer Bottom => layers.Any() ? layers[0] : throw new InvalidOperationException("Layer stack is empty.");
    public int Count => layers.Count;

    public ILayer Add(string layerName)
    {
        if (layers.Any(l => l.Name == layerName))
            throw new ArgumentException($"A layer already exists with the name '{layerName}'.", nameof(layerName));

        Layer layer = new(this, layerName)
        {
            Index = layers.Count
        };
        layers.Add(layer);

        return layer;
    }

    public void Remove(string layerName)
    {
        var layer = layers.FirstOrDefault(l => l.Name == layerName);
        if (layer is null) return;
        
        Remove(layer);
    }

    void UpdateIndices()
    {
        for (int i = 0; i < layers.Count; i++)
            layers[i].Index = i;
    }

    public void Remove(ILayer layer)
    {
        if (layer is not Layer layerImpl) return;

        layers.Remove(layerImpl);
        UpdateIndices();
    }

    public void Clear()
    {
        layers.Clear();
    }

    public int IndexOf(string layerName) => layers.FindIndex(l => l.Name == layerName);

    public int IndexOf(ILayer layer)
    {
        if (layer is not Layer layerImpl) return -1;
        return layers.IndexOf(layerImpl);
    }

    public void Move(ILayer layer, int toIndex)
    {
        if (layer is not Layer layerImpl) return;

        layers.Remove(layerImpl);
        layers.Insert(toIndex, layerImpl);

        UpdateIndices();
    }
    public void Move(int fromIndex, int toIndex) => Move(layers[fromIndex], toIndex);

    public IEnumerator<ILayer> GetEnumerator() => layers.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}