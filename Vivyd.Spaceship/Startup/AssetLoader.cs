using Vivyd.AssetLoaders;
using Vivyd.ECS.Systems;
using Vivyd.Spritesheets.Assets.AssetLoaders;

namespace Vivyd.Spaceship;

public class AssetLoaderSystem : EntitySystem
{
    public override void Execute()
    {
        var assets = Services.Get<IAssetDirectoryLoader>().Load("Assets");
        Services.Get<TextureAtlasBinder>().CreateAllInto(assets!);
        Services.Set(assets);
    }
}