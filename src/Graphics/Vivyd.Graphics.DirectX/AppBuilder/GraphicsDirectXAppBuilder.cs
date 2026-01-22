using Vivyd.AssetLoaders;
using Vivyd.Assets.AssetLoaders.Filters;
using Vivyd.Graphics.DirectX.Assets.AssetLoaders;
using Vivyd.Graphics.DirectX.Buffers;
using Vivyd.Graphics.DirectX.Textures;
using Vivyd.Graphics.SwapChains;

namespace Vivyd.Graphics.DirectX.AppBuilder;

public static class GraphicsDirectXAppBuilder
{
    public static IApp AddGraphicsDirectX(this IApp app)
    {
        var graphics = new GraphicsDirectX();

        app.Services
            .Add<IGraphics>(graphics)
            .Add<ISwapChainSource>(graphics)
            .Add<ITextureFactory>(new TextureFactoryDirectX(graphics.Device))
            .Add<IGraphicsBufferFactory>(new GraphicsBufferFactoryDirectX(graphics.Device));

        var imageLoader = new ImageFileLoaderDirectX(graphics.Device);
        var vertexShaderLoader = new VertexShaderFileLoaderDirectX(graphics.Device);
        var fragmentShaderLoader = new FragmentShaderFileLoaderDirectX(graphics.Device);

        app.Services
            .Add<IAssetFileLoader<ITexture>>(imageLoader)
            .Add<IAssetFileLoader<IVertexShader>>(vertexShaderLoader)
            .Add<IAssetFileLoader<IFragmentShader>>(fragmentShaderLoader);

        if (!app.Services.Has<IAssetDirectoryLoader>()) 
            return app;

        app.Services.Get<IAssetDirectoryLoader>()
            .Add(imageLoader.WithExtension(".png", ".bmp", ".jpg"))
            .Add(vertexShaderLoader.WithExtension(".vert"))
            .Add(fragmentShaderLoader.WithExtension(".frag"));

        return app;
    }
}