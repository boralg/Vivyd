using FontStashSharp;
using FontStashSharp.Interfaces;

namespace Vivyd.TextRendering;

/// <inheritdoc cref="ISizedFont"/>
public class SizedFont : AssetId, ISizedFont
{
    DynamicSpriteFont font;

    public SizedFont(DynamicSpriteFont font)
    {
        this.font = font;
    }

    public int Size => font.FontSize;
    public int LineHeight => font.LineHeight;

    public Vector2 Measure(string text) => font.MeasureString(text);

    /// <summary>
    /// Draws the specified text using the specified font stash renderer at the given position.
    /// </summary>
    /// <param name="fontStashRenderer">The font stash renderer to use for drawing the text.</param>
    /// <param name="text">The text to draw.</param>
    /// <param name="position">The position at which to draw the text.</param>
    public void DrawText(IFontStashRenderer fontStashRenderer, string text, Vector2 position) =>
        font.DrawText(fontStashRenderer, text, new(position.X, position.Y), System.Drawing.Color.White);
}