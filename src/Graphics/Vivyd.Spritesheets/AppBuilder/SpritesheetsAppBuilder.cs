using Vivyd.AssetLoaders;
using Vivyd.Assets.AssetLoaders;
using Vivyd.Assets.AssetLoaders.Filters;
using Vivyd.Spritesheets.Assets;
using Vivyd.Spritesheets.Assets.AssetLoaders;

namespace Vivyd.Spritesheets.AppBuilder;

public static class SpritesheetsAppBuilder
{
    public static IApp AddSpritesheets(this IApp app)
    {
        if (!app.Services.Has<IDataFileLoader>())
            throw new InvalidOperationException("Data File Loader service not found. Initializing Spritesheet loader cannot continue.");

        var atlasDescriptorLoader = new AssetFileExtensionFilter<TextureAtlasDescriptor>(
             (AssetFileLoader<TextureAtlasDescriptor>)app.Services.Get<IDataFileLoader>().ToAssetFileLoader<TextureAtlasDescriptor>(),
             ".sheet");

        app.Services.Add<IAssetFileLoader<TextureAtlasDescriptor>>(atlasDescriptorLoader);

        if (app.Services.Has<IAssetDirectoryLoader>())
        {
            app.Services.Get<IAssetDirectoryLoader>().Add(atlasDescriptorLoader);
        }

        app.Services.Add<TextureAtlasBinder>(new());

        return app;
    }
}