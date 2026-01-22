using Vivyd.AssetLoaders;
using Vivyd.Assets.AssetLoaders.Filters;
using Vivyd.Graphics;
using Vivyd.TextRendering;
using Vivyd.TextRendering.Assets.AssetLoaders;

namespace Vivyd.Rendering.AppBuilder;

public static class TextRenderingAppBuilder
{
    static IAssetBundle LoadSpriteShaders(this IApp app)
    {
        var spriteShadersPath = "CoreAssets/Vivyd.Renderer/SpriteShaders";
        var assets = app.Services.Get<IAssetDirectoryLoader>().Load(spriteShadersPath)
                     ?? throw new DirectoryNotFoundException($"The directory '{spriteShadersPath}' cannot be found.");

        return assets;
    }

    public static IApp AddFontLoader(this IApp app)
    {
        var fontLoader = new FontFileLoader();

        app.Services.Add<IAssetFileLoader<IFont>>(fontLoader);

        if (!app.Services.Has<IAssetDirectoryLoader>())
            return app;

        app.Services.Get<IAssetDirectoryLoader>()
            .Add(fontLoader.WithExtension(".ttf"));

        return app;
    }

    public static IApp AddTextRenderer(this IApp app)
    {
        var graphics = app.Services.Get<IGraphics>();
        var textureFactory = app.Services.Get<ITextureFactory>();
        var graphicsBufferFactory = app.Services.Get<IGraphicsBufferFactory>();

        var assets = app.LoadSpriteShaders();

        var quadBuilderName = "CoreAssets/Vivyd.Renderer/SpriteShaders/quadBuilder.vert";
        var textQuadBuilder = app.Services.Get<IAssetFileLoader<IVertexShader>>().Load(quadBuilderName)
                          ?? throw new FileNotFoundException($"Default Vertex Shader '{quadBuilderName}' not found.");

        var atlasQuadBuilder = app.Services.Get<IAssetFileLoader<IVertexShader>>().Load(quadBuilderName)
                               ?? throw new FileNotFoundException($"Default Vertex Shader '{quadBuilderName}' not found.");

        var defaultFragmentShaderName = "default";
        var defaultFragmentShader = assets.Get<IFragmentShader>(defaultFragmentShaderName)!
                                    ?? throw new FileNotFoundException($"Default Fragment Shader '{defaultFragmentShaderName}' not found.");

        app.Services.Add<ITextRenderer>(
            new TextRenderer(
                graphics,
                textureFactory,
                graphicsBufferFactory,
                textQuadBuilder,
                atlasQuadBuilder,
                new DefaultSpriteMaterial(defaultFragmentShader)
                {
                    TextureSampler = new(TextureFilterMode.Linear),
                }
            ));

        app.AddFontLoader();

        return app;
    }
}