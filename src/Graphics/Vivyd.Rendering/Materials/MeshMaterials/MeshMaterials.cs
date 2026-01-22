using Vivyd.Graphics;

namespace Vivyd.Rendering;

/// <summary>
/// A collection of common <see cref="IMeshMaterial"/>s.
/// </summary>
public class MeshMaterials
{
    public ColoredMeshMaterial Colored { get; }
    public SolidColoredMeshMaterial SolidColored { get; }
    public TexturedMeshMaterial Textured { get; }

    public MeshMaterials(IAssetBundle meshMaterialAssets)
    {
        var (vert, frag) = LoadShaders(meshMaterialAssets, "color");
        Colored = new(vert, frag);

        (vert, frag) = LoadShaders(meshMaterialAssets, "solidColor");
        SolidColored = new(vert, frag, Color.White);

        (vert, frag) = LoadShaders(meshMaterialAssets, "texture");
        Textured = new(vert, frag, null!, new());
    }

    (IVertexShader vertex, IFragmentShader fragment) LoadShaders(IAssetBundle assets, string name) => 
        (LoadVertexShader(assets, name), LoadFragmentShader(assets, name));

    IVertexShader LoadVertexShader(IAssetBundle assets, string name) =>
        assets.Get<IVertexShader>(name)
        ?? throw new FileNotFoundException($"Default Vertex Shader with name '{name}' not found.");
    IFragmentShader LoadFragmentShader(IAssetBundle assets, string name) =>
        assets.Get<IFragmentShader>(name)
        ?? throw new FileNotFoundException($"Default Fragment Shader with name '{name}' not found.");
}