using Vivyd.AssetLoaders;

namespace Vivyd.Assets.AssetLoaders;

/// <inheritdoc cref="IAssetDirectoryLoader"/>
public class AssetDirectoryLoader : AssetFileLoader<IAssetBundle>, IAssetDirectoryLoader
{
    List<IAssetFileLoader<object>> loaders;

    public AssetDirectoryLoader()
    {
        loaders = new();
    }

    public IAssetDirectoryLoader Add(IAssetFileLoader<object> fileAssetLoader)
    {
        loaders.Add(fileAssetLoader);
        return this;
    }

    /// <summary>
    /// Loads all assets from the specified directory and returns them in an asset bundle.
    /// </summary>
    /// <param name="path">The file path of the directory to load.</param>
    /// <returns>An asset bundle containing all successfully loaded assets, with their names corresponding to the original file names, with file extensions removed.</returns>
    public override IAssetBundle Load(string path)
    {
        if (!Directory.Exists(path)) 
            throw new ArgumentException($"The directory '{path}' does not exist.");

        AssetBundle assets = new();
        LoadTo(path, assets);
        
        return assets;
    }

    /// <summary>
    /// Loads all assets from the specified directory and adds them to an asset bundle.
    /// </summary>
    /// <param name="path">The file path of the directory to load.</param>
    /// <param name="assetBundle">The asset bundle to add the loaded assets to, with their names corresponding to the original file names, with file extensions removed.</param>
    public void LoadTo(string path, IAssetBundle assets)
    {
        var files = Directory.GetFiles(path, "*", SearchOption.AllDirectories)
            .Select(name => (name, GetAssetName(path, name)))
            .ToHashSet();
        HashSet<(string, string)> loaded = new();

        foreach (var loader in loaders)
        {
            foreach (var (file, name) in files)
            {
                if (loader.LoadTo(file, name, assets) is not null)
                    loaded.Add((file, name));
            }

            files.ExceptWith(loaded);
            loaded.Clear();
        }
    }

    string GetAssetName(string rootDir, string file)
    {
        file = Path.GetRelativePath(rootDir, file);
        file = Path.ChangeExtension(file, null);

        return file.Replace(Path.DirectorySeparatorChar, '/');
    }
}