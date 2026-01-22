using Vivyd.Graphics;

namespace Vivyd.Rendering;

/// <summary>
/// A collection of common <see cref="SpriteMaterial"/>s.
/// </summary>
public class SpriteMaterials
{
    public DefaultSpriteMaterial Default { get; }
    public TintedSpriteMaterial Tinted { get; }

    public SpriteMaterials(IAssetBundle spriteMaterialAssets)
    {
        Default = new(LoadFragmentShader(spriteMaterialAssets, "default"));
        Tinted = new(LoadFragmentShader(spriteMaterialAssets, "tint"), Color.White);
    }

    IFragmentShader LoadFragmentShader(IAssetBundle assets, string name) =>
        assets.Get<IFragmentShader>(name)
        ?? throw new FileNotFoundException($"Default Fragment Shader with name '{name}' not found.");
}