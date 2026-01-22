namespace Vivyd.AssetLoaders;

/// <summary>
/// Represents a loader for collections of assets from directories.
/// </summary>
public interface IAssetDirectoryLoader : IAssetFileLoader<IAssetBundle>
{
    /// <summary>
    /// Registers an IAssetFileLoader to load compatible assets from files within a directory.
    /// </summary>
    /// <param name="fileAssetLoader">The IAssetFileLoader to add.</param>
    /// <returns>The IAssetDirectoryLoader with the added IAssetFileLoader.</returns>
    IAssetDirectoryLoader Add(IAssetFileLoader<object> fileAssetLoader);
}