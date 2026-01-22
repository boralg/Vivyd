using Vivyd.Graphics;

namespace Vivyd.Spritesheets;

public interface ITextureAtlas<T>
{
    ITexture Texture { get; }

    int UnitWidth { get; }
    int UnitHeight { get; }

    RectangleF Get(T index);

    public int SliceCount => Texture.Width / UnitWidth * Texture.Height / UnitHeight;
}