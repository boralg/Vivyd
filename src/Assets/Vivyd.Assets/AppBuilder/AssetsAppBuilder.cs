using Vivyd.AssetLoaders;
using Vivyd.Assets.AssetLoaders;
using Vivyd.Assets.AssetSerializers;
using Vivyd.AssetSerializers;

namespace Vivyd.Assets.AppBuilder;

public static class AssetsAppBuilder
{
    public static IApp AddDefaultAssetManagement(this IApp app)
    {
        app.Services
            .Add<IAssetDirectoryLoader>(new AssetDirectoryLoader())
            .Add<IDataFileLoader>(new DataFileLoader())
            .Add<IDataFileSerializer>(new DataFileSerializer());

        return app;
    }
}