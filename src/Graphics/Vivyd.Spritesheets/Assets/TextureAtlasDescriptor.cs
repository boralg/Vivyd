namespace Vivyd.Spritesheets.Assets;

public record TextureAtlasDescriptor() : AssetIdRecord, ITextureAtlasDescriptor<int>
{
    public int UnitWidth;
    public int UnitHeight;
}