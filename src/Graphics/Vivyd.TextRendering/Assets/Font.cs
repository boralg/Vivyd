using FontStashSharp;

namespace Vivyd.TextRendering;

/// <inheritdoc cref="IFont"/>
public class Font : AssetId, IFont
{
    FontSystem fontSystem;
    Dictionary<int, SizedFont> sizedFonts;

    public Font(params byte[][] fontByteArrays)
    {
        fontSystem = new(new()
        {
            PremultiplyAlpha = false
        });
        foreach (var bytes in fontByteArrays)
            fontSystem.AddFont(bytes);

        sizedFonts = new();
    }

    public ISizedFont OfSize(int size)
    {
        if (sizedFonts.TryGetValue(size, out var font))
            return font;

        font = new(fontSystem.GetFont(size));

        sizedFonts.Add(size, font);
        return font;
    }

    public Vector2 Measure(string text, int size) => fontSystem.GetFont(size).MeasureString(text);
}