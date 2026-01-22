namespace Vivyd;

/// <summary>
/// Represents a collection of assets. The bundle is marked with a unique ID.
/// </summary>
public interface IAssetBundle : IAssetId<int>
{
    /// <summary>
    /// Retrieves the asset with the specified name and type from the asset bundle.
    /// </summary>
    /// <typeparam name="T">The type of the asset to retrieve.</typeparam>
    /// <param name="name">The name of the asset to retrieve.</param>
    /// <returns>The asset if found; otherwise, null.</returns>
    T? Get<T>(string name);

    /// <summary>
    /// Determines if the asset bundle contains an asset with the specified name and type.
    /// </summary>
    /// <typeparam name="T">The type of the asset to check for.</typeparam>
    /// <param name="name">The name of the asset to check for.</param>
    /// <returns>true if the asset bundle contains the asset; otherwise, false.</returns>
    bool Has<T>(string name);

    /// <summary>
    /// Adds the specified asset with the specified name to the asset bundle.
    /// </summary>
    /// <typeparam name="T">The type of the asset to add.</typeparam>
    /// <param name="name">The name of the asset to add.</param>
    /// <param name="asset">The asset to add to the asset bundle.</param>
    /// <returns>The asset bundle after adding the asset.</returns>
    IAssetBundle Add<T>(string name, T asset);

    /// <summary>
    /// Adds the contents of the specified asset bundle to this asset bundle.
    /// </summary>
    /// <param name="assetBundle">The asset bundle to add.</param>
    /// <returns>The asset bundle after adding the specified asset bundle.</returns>
    IAssetBundle Add(IAssetBundle assetBundle);

    /// <summary>
    /// Retrieves all assets with the specified type from the asset bundle.
    /// </summary>
    /// <typeparam name="T">The type of the assets to retrieve.</typeparam>
    /// <returns>A dictionary of all assets of the specified type, associated with their names.</returns>
    IReadOnlyDictionary<string, T> All<T>() where T : class;
}