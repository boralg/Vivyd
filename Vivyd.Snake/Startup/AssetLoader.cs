using Vivyd.AssetLoaders;
using Vivyd.ECS.Systems;

namespace Vivyd.Snake;

public class AssetLoaderSystem : EntitySystem
{
    public override void Execute()
    {
        var assets = Services.Get<IAssetDirectoryLoader>().Load("Assets");
        Services.Set(assets);
    }
}
