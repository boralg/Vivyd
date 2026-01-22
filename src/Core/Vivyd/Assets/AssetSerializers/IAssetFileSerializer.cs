namespace Vivyd.AssetSerializers;

/// <summary>
/// Represents a serializer to save assets of the specified type into files.
/// </summary>
/// <typeparam name="T">The type of the assets to serialize.</typeparam>
public interface IAssetFileSerializer<in T>
{
    /// <summary>
    /// Saves an asset to the specified file.
    /// </summary>
    /// <param name="path">The file path to save the asset to.</param>
    /// <param name="asset">The asset to save.</param>
    void Save(string path, T asset);
}