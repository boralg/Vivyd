using Vivyd.Graphics;

namespace Vivyd.Spritesheets.Assets.AssetLoaders;

public class TextureAtlasBinder
{
    public ITextureAtlas<int> Create(TextureAtlasDescriptor descriptor, ITexture texture)
    {
        if (texture.Width % descriptor.UnitWidth != 0 || texture.Height % descriptor.UnitHeight != 0)
            throw new ArgumentException("The specified texture cannot be split into subregions defined by the texture atlas descriptor.");

        return new TextureAtlas(texture, descriptor.UnitWidth, descriptor.UnitHeight);
    }

    public void CreateAllInto(IAssetBundle assetBundle)
    {
        foreach (var (name, desc) in assetBundle.All<TextureAtlasDescriptor>())
            assetBundle.Add(name, Create(desc, assetBundle.Get<ITexture>(name)!));
    }
}
