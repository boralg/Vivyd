using Vivyd.AssetLoaders;
using Vivyd.Graphics;
using Vivyd.Rendering.MeshRendering;
using Vivyd.Rendering.SpriteRendering;

namespace Vivyd.Rendering.AppBuilder;

public static class RenderingAppBuilder
{
    static IAssetBundle LoadSpriteShaders(this IApp app)
    {
        var spriteShadersPath = "CoreAssets/Vivyd.Renderer/SpriteShaders";
        var assets = app.Services.Get<IAssetDirectoryLoader>().Load(spriteShadersPath)
                     ?? throw new DirectoryNotFoundException($"The directory '{spriteShadersPath}' cannot be found.");

        return assets;
    }

    public static IApp AddSpriteMaterials(this IApp app)
    {
        app.Services.Add(new SpriteMaterials(app.LoadSpriteShaders()));
        return app;
    }

    public static IApp AddSpriteRenderer(this IApp app)
    {
        var graphics = app.Services.Get<IGraphics>();
        var graphicsBufferFactory = app.Services.Get<IGraphicsBufferFactory>();

        var assets = app.LoadSpriteShaders();

        var quadBuilderName = "quadBuilder";
        var quadBuilder = assets.Get<IVertexShader>(quadBuilderName)
                          ?? throw new FileNotFoundException($"Default Vertex Shader '{quadBuilderName}' not found.");

        var defaultFragmentShaderName = "default";
        var defaultFragmentShader = assets.Get<IFragmentShader>(defaultFragmentShaderName)!
                                    ?? throw new FileNotFoundException($"Default Fragment Shader '{defaultFragmentShaderName}' not found.");

        app.Services.Add<ISpriteRenderer>(
            new SpriteRenderer(
                new RendererPipeline(Matrix4.Identity, new(), new(), null!),
                graphics,
                graphicsBufferFactory,
                quadBuilder,
                new DefaultSpriteMaterial(defaultFragmentShader)
            ));

        return app;
    }

    static IAssetBundle LoadMeshShaders(this IApp app)
    {
        var meshShadersPath = "CoreAssets/Vivyd.Renderer/MeshShaders";
        var assets = app.Services.Get<IAssetDirectoryLoader>().Load(meshShadersPath)
                     ?? throw new DirectoryNotFoundException($"The directory '{meshShadersPath}' cannot be found.");

        return assets;
    }

    public static IApp AddMeshMaterials(this IApp app)
    {
        app.Services.Add(new MeshMaterials(app.LoadMeshShaders()));
        return app;
    }

    public static IApp AddMeshRenderer(this IApp app)
    {
        var graphics = app.Services.Get<IGraphics>();

        app.Services.
            Add<IMeshFactory>(new MeshFactory(app.Services.Get<IGraphicsBufferFactory>())).
            Add<IMeshRenderer>(
            new MeshRenderer(
                new RendererPipeline(Matrix4.Identity, new(), new(), null!),
                graphics
            ));

        return app;
    }
}