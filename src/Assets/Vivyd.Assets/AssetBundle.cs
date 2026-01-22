namespace Vivyd.Assets;

/// <inheritdoc cref="IAssetBundle"/>
public class AssetBundle : IAssetBundle
{
    public int Id { get; } = IAssetId.GetInt();

    Dictionary<Type, Dictionary<string, object>> assets;

    public AssetBundle()
    {
        assets = new();
    }

    public IAssetBundle Add<T>(string name, T asset)
    {
        ArgumentNullException.ThrowIfNull(asset);
        AddInternal(name, typeof(T), asset);

        return this;
    }

    /*public Assets Add(string name, Type type, object asset)
    {
        ArgumentNullException.ThrowIfNull(asset);
        if (!asset.GetType().IsAssignableTo(type))
            throw new ArgumentException(
                $"The asset of type {asset.GetType().Name} is not assignable to the type {type.Name}.");

        AddInternal(name, type, asset);

        return this;
    }*/

    void AddInternal(string name, Type type, object asset)
    {
        if (!assets.TryGetValue(type, out var assetStore))
        {
            assetStore = new();
            assets.Add(type, assetStore);
        }

        assetStore[name] = asset;
    }

    public IAssetBundle Add(IAssetBundle assetBundle)
    {
        if (assetBundle is AssetBundle assetBundleImpl)
            return Add(assetBundleImpl);

        throw new NotImplementedException();
    }

    /// <summary>
    /// Adds the contents of the specified asset bundle to this asset bundle.
    /// </summary>
    /// <param name="assetBundle">The asset bundle to add.</param>
    /// <returns>The asset bundle after adding the specified asset bundle.</returns>
    IAssetBundle Add(AssetBundle assetBundle)
    {
        // Merge the two dictionaries, duplicate elements are kept from the newly added dictionaries
        foreach (var (type, newAssetStore) in assetBundle.assets)
        {
            if (!assets.TryGetValue(type, out var assetStore))
            {
                assets.Add(type, new(newAssetStore));
                continue;
            }

            // Any preexisting elements of the original dictionary are overwritten
            foreach (var (key, value) in newAssetStore)
                assetStore[key] = value;
        }

        return this;
    }

    public T Get<T>(string name)
    {
        if (!assets.TryGetValue(typeof(T), out var assetStore) || !assetStore.TryGetValue(name, out var asset))
            throw new ArgumentException($"Asset of type {typeof(T).Name} with name '{name}' not found.", name);

        return (T)asset;
    }

    public bool Has<T>(string name) => !assets.TryGetValue(typeof(T), out var assetStore) || !assetStore.ContainsKey(name);

    public IReadOnlyDictionary<string, T> All<T>() where T : class
    {
        Dictionary<string, T> allAssets = new();
        foreach (var (k, v) in assets[typeof(T)])
        {
            allAssets.Add(k, (T)v);
        }

        return allAssets.AsReadOnly();
    }
}