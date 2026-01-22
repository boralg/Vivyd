namespace Vivyd.Assets.AssetLoaders.Filters;

/// <summary>
/// Represents an asset file filter, used to filter assets based on custom criteria.
/// </summary>
/// <typeparam name="T">The type of the assets to load. Must be a reference type.</typeparam>
public abstract class AssetFileFilter<T> : AssetFileLoader<T> where T : class
{
    /// <summary>
    /// The AssetFileLoader that is used if the asset matches the filter criteria.
    /// </summary>
    protected AssetFileLoader<T> Loader { get; }


    /// <summary>
    /// Initializes a new AssetFileFilter.
    /// </summary>
    /// <param name="loader">The AssetFileLoader that is used if the asset matches the filter criteria.</param>
    protected AssetFileFilter(AssetFileLoader<T> loader)
    {
        Loader = loader;
    }

    /// <summary>
    /// Determines whether the specified file path matches the filter criteria.
    /// </summary>
    /// <param name="path">The file path to check.</param>
    /// <returns>True if the file path matches the filter criteria, false otherwise.</returns>
    public abstract bool Matches(string path);

    /// <summary>
    /// Loads an asset from the specified file path if it matches the filter criteria.
    /// </summary>
    /// <param name="path">The file path of the asset to load.</param>
    /// <returns>The loaded asset, or null if the asset could not be loaded or does not match the filter criteria.</returns>
    public override T? Load(string path) => Matches(path) ? Loader.Load(path) : null;
}