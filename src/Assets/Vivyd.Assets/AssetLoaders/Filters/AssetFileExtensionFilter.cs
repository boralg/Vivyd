namespace Vivyd.Assets.AssetLoaders.Filters;

/// <summary>
/// Represents an asset file filter based on file extensions.
/// </summary>
/// <typeparam name="T">The type of the assets to load. Must be a reference type.</typeparam>
public class AssetFileExtensionFilter<T> : AssetFileFilter<T> where T : class
{
    string[] extensions;

    /// <summary>
    /// Initializes a new instance of the AssetFileExtensionFilter class.
    /// </summary>
    /// <param name="loader">The AssetFileLoader that is used if the asset file path has the proper file extension.</param>
    /// <param name="extensions">An array of file extensions that are allowed by this filter.</param>
    public AssetFileExtensionFilter(AssetFileLoader<T> loader, params string[] extensions) : base(loader)
    {
        this.extensions = extensions;
    }

    /// <summary>
    /// Determines whether the specified file path has an extension that matches the allowed extensions.
    /// </summary>
    /// <param name="path">The file path to check.</param>
    /// <returns>True if the file path has an allowed extension, false otherwise.</returns>
    public override bool Matches(string path)
    {
        var extension = Path.GetExtension(path);
        return extensions.Any(extension.Equals);
    }
}

/// <summary>
/// Provides extension methods for the AssetFileExtensionFilter.
/// </summary>
public static class FileAssetExtensionFilterExtensions
{
    /// <summary>
    /// Creates a new AssetFileExtensionFilter for the specified AssetFileLoader and allowed extensions.
    /// </summary>
    /// <typeparam name="T">The type of the assets to load. Must be a reference type.</typeparam>
    /// <param name="loader">The AssetFileLoader that is used if the asset file path has the proper file extension.</param>
    /// <param name="extensions">An array of file extensions that are allowed by the filter.</param>
    /// <returns>A new AssetFileExtensionFilter wrapping the AssetFileLoader.</returns>
    public static AssetFileExtensionFilter<T> WithExtension<T>(this AssetFileLoader<T> loader, params string[] extensions) where T : class =>
    new(loader, extensions);
}