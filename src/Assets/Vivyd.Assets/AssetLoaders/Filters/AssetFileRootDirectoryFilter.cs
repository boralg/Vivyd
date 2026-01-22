namespace Vivyd.Assets.AssetLoaders.Filters;

/// Represents an asset file filter based on the root directory of the file path.
/// </summary>
/// <typeparam name="T">The type of the assets to load. Must be a reference type.</typeparam>
public class AssetFileRootDirectoryFilter<T> : AssetFileFilter<T> where T : class
{
    string directoryName;


    /// <summary>
    /// Initializes a new instance of the AssetFileRootDirectoryFilter class.
    /// </summary>
    /// <param name="loader">The AssetFileLoader that is used if the asset file path has the root directory.</param>
    /// <param name="directoryName">The root directory name that is allowed by this filter.</param>
    public AssetFileRootDirectoryFilter(AssetFileLoader<T> loader, string directoryName) : base(loader)
    {
        this.directoryName = directoryName;
    }

    /// <summary>
    /// Determines whether the specified file path has a root directory that matches the allowed directory.
    /// </summary>
    /// <param name="path">The file path to check.</param>
    /// <returns>True if the file path has an allowed root directory, false otherwise.</returns>
    public override bool Matches(string path) => Path.GetPathRoot(path) == directoryName;
}

/// <summary>
/// Provides extension methods for the AssetFileLoader class related to root directory filtering.
/// </summary>
public static class FileAssetRootDirectoryFilterExtensions
{
    /// <summary>
    /// Creates a new AssetFileRootDirectoryFilter for the specified AssetFileLoader and allowed root directory.
    /// </summary>
    /// <typeparam name="T">The type of the assets to load. Must be a reference type.</typeparam>
    /// <param name="loader">The AssetFileLoader that is used if the asset file path has the proper file extension.</param>
    /// <param name="directoryName">The root directory name that is allowed by the filter.</param>
    /// <returns>A new AssetFileRootDirectoryFilter instance.</returns>
    public static AssetFileRootDirectoryFilter<T> WithRootDirectory<T>(this AssetFileLoader<T> loader, string directoryName) where T : class =>
        new(loader, directoryName);
}