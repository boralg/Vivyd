using Vivyd.AssetSerializers;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Vivyd.Assets.AssetSerializers;

/// <inheritdoc cref="IDataFileSerializer"/>
public class DataFileSerializer : IDataFileSerializer
{
    ISerializer serializer;

    public DataFileSerializer()
    {
        serializer = new SerializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .Build();
    }

    public void Save(string path, object asset)
    {
        StreamWriter writer = new(path);
        serializer.Serialize(writer, asset);
        writer.Close();
    }
}