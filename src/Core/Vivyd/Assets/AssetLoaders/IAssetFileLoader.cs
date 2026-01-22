namespace Vivyd.AssetLoaders;

/// <summary>
/// Represents a loader that loads assets of a specific type from files.
/// </summary>
/// <typeparam name="T">The type of the assets to load. Must be a reference type.</typeparam>
public interface IAssetFileLoader<out T> where T : class
{
    /// <summary>
    /// Loads an asset from the specified file.
    /// </summary>
    /// <param name="path">The file path of the asset to load.</param>
    /// <returns>The loaded asset, or null if the asset could not be loaded.</returns>
    T? Load(string path);

    /// <summary>
    /// Loads an asset from the specified file and adds it to an asset bundle with the given name.
    /// </summary>
    /// <param name="path">The file path of the asset to load.</param>
    /// <param name="name">The name to assign to the asset in the asset bundle.</param>
    /// <param name="assetBundle">The asset bundle to add the loaded asset to.</param>
    /// <returns>The loaded asset, or null if the asset could not be loaded.</returns>
    public T? LoadTo(string path, string name, IAssetBundle assetBundle)
    {
        var asset = Load(path);
        if (asset is null) return null;

        assetBundle.Add(name, asset);
        return asset;
    }
}