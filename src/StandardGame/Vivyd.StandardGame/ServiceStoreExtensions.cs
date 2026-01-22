using Vivyd.Audio;
using Vivyd.Graphics;
using Vivyd.Rendering;

namespace Vivyd.StandardGame;

public static class ServiceStoreExtensions
{
    /// <summary>
    /// Retireves an asset of type <typeparamref name="T"/> from the currently registered <see cref="IAssetBundle"/>.
    /// </summary>
    /// <typeparam name="T">The type of the asset to retrieve.</typeparam>
    /// <param name="services">The <see cref="IServiceStore"/> containing the <see cref="IAssetBundle"/>.</param>
    /// <param name="name">The name of the asset to retrieve.</param>
    /// <returns>The asset if found; otherwise, null.</returns>
    public static T? GetAsset<T>(this IServiceStore services, string name) => services.Get<IAssetBundle>().Get<T>(name);

    /// <summary>
    /// Retireves a <see cref="ITexture"/> from the currently registered <see cref="IAssetBundle"/>.
    /// </summary>
    /// <param name="services">The <see cref="IServiceStore"/> containing the <see cref="IAssetBundle"/>.</param>
    /// <param name="name">The name of the texture to retrieve.</param>
    /// <returns>The texture if found; otherwise, null.</returns>
    public static ITexture? GetTexture(this IServiceStore services, string name) => services.GetAsset<ITexture>(name);

    /// <summary>
    /// Retireves an <see cref="IAudio"/> from the currently registered <see cref="IAssetBundle"/>.
    /// </summary>
    /// <param name="services">The <see cref="IServiceStore"/> containing the <see cref="IAssetBundle"/>.</param>
    /// <param name="name">The name of the audio to retrieve.</param>
    /// <returns>The audio if found; otherwise, null.</returns>
    public static IAudio? GetAudio(this IServiceStore services, string name) => services.GetAsset<IAudio>(name);


    /// <summary>
    /// Retireves a <see cref="ILayer"/> from the currently registered <see cref="ILayerStack"/>.
    /// </summary>
    /// <param name="services">The <see cref="IServiceStore"/> containing the <see cref="ILayerStack"/>.</param>
    /// <param name="name">The name of the layer to retrieve.</param>
    /// <returns>The layer.</returns>
    public static ILayer GetLayer(this IServiceStore services, string name) => services.Get<ILayerStack>().Get(name);
}
