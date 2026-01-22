using Vivyd.AssetLoaders;
using Vivyd.Assets.AssetLoaders.Filters;
using Vivyd.Audio.Silk.Assets.AssetLoaders;

namespace Vivyd.Audio.Silk.AppBuilder;

public static class AudioOpenALAppBuilder
{
    public static IApp AddAudioOpenAL(this IApp app)
    {
        var audioContext = new AudioContextOpenAL();

        app.Services.Add<IAudioSourceFactory>(new AudioSourceFactoryOpenAL(audioContext));

        var audioLoader = new AudioFileLoaderOpenAL(audioContext);
        app.Services.Add<IAssetFileLoader<IAudio>>(audioLoader);

        if (!app.Services.Has<IAssetDirectoryLoader>())
            return app;

        app.Services.Get<IAssetDirectoryLoader>().Add(audioLoader.WithExtension(".wav"));

        return app;
    }
}