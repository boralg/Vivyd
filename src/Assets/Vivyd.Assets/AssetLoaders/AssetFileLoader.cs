using Vivyd.AssetLoaders;

namespace Vivyd.Assets.AssetLoaders;

/// <inheritdoc cref="IAssetFileLoader{T}" />
public abstract class AssetFileLoader<T> : IAssetFileLoader<T> where T : class
{
    public abstract T? Load(string path);
}