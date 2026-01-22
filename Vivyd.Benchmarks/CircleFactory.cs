using Vivyd.Graphics;

namespace Vivyd.Benchmarks;

public class CircleFactory
{
    ITextureFactory textureFactory;

    public CircleFactory(ITextureFactory textureFactory)
    {
        this.textureFactory = textureFactory;
    }

    public ITexture Create(int radius, Color color)
    {
        int diameter = radius * 2;
        int radiusSq = radius * radius;
        Color[,] colors = new Color[diameter, diameter];

        for (int x = 0; x < diameter; x++)
            for (int y = 0; y < diameter; y++)
                colors[x, y] = (x - radius) * (x - radius) + (y - radius) * (y - radius) <= radiusSq ? color : Color.Transparent;

        return textureFactory.Create(colors);
    }
}