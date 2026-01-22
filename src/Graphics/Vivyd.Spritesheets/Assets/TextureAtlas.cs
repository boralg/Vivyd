using Vivyd.Graphics;

namespace Vivyd.Spritesheets;

public record TextureAtlas(ITexture Texture, int UnitWidth, int UnitHeight) : AssetIdRecord, ITextureAtlas<int>
{
    public int Width => Texture.Width;

    public int Height => Texture.Height;

    public RectangleF Get(int index)
    {
        int unitsW = Width / UnitWidth;
        //int unitsH = Height / UnitHeight;

        return new RectangleF((index % unitsW) * UnitWidth, (index / unitsW) * UnitHeight, UnitWidth, UnitHeight);
    }

    public void Dispose()
    { }
}