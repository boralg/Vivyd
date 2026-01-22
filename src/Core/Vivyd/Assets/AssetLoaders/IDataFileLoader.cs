namespace Vivyd.AssetLoaders;

/// <summary>
/// A generic loader that loads data from files.
/// </summary>
public interface IDataFileLoader
{
    /// <summary>
    /// Loads data of the specified type from the given file.
    /// </summary>
    /// <typeparam name="T">The type of data to load.</typeparam>
    /// <param name="path">The file path of the data to load.</param>
    /// <returns>The loaded data.</returns>
    T Load<T>(string path);

    /// <summary>
    /// Converts the IDataFileLoader to an IAssetFileLoader for the specified asset type.
    /// </summary>
    /// <typeparam name="T">The type of the assets to load. Must be a reference type.</typeparam>
    /// <returns>An IAssetFileLoader for the specified asset type.</returns>
    IAssetFileLoader<T> ToAssetFileLoader<T>() where T : class;
}