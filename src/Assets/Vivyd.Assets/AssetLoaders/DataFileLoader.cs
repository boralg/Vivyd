using Vivyd.AssetLoaders;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Vivyd.Assets.AssetLoaders;

/// <inheritdoc cref="IDataFileLoader"/>
public class DataFileLoader : IDataFileLoader
{
    IDeserializer deserializer;
    public DataFileLoader()
    {
        deserializer = new DeserializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .Build();
    }

    public T Load<T>(string path)
    {
        StreamReader reader = new(path);
        var asset = deserializer.Deserialize<T>(reader);
        reader.Close();

        return asset;
    }

    public IAssetFileLoader<T> ToAssetFileLoader<T>() where T : class => new DataFileLoader<T>(this);
}

/// <summary>
/// Represents a generic loader that loads data of a specific type from files.
/// <typeparam name="T">The type of data to load.</typeparam>
/// </summary>
public class DataFileLoader<T> : AssetFileLoader<T> where T : class
{
    DataFileLoader dataFileLoader;

    public DataFileLoader()
    {
        dataFileLoader = new();
    }

    public DataFileLoader(DataFileLoader dataFileLoader)
    {
        this.dataFileLoader = dataFileLoader;
    }

    /// <summary>
    /// Loads data of the specified type from the given file.
    /// </summary>
    /// <typeparam name="T">The type of data to load.</typeparam>
    /// <param name="path">The file path of the data to load.</param>
    /// <returns>The loaded data.</returns>
    public override T Load(string path) => dataFileLoader.Load<T>(path);
}