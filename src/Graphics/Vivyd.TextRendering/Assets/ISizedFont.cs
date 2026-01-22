namespace Vivyd.TextRendering;

/// <summary>
/// Represents a font with a specific size.
/// </summary>
public interface ISizedFont : IAssetId<int>
{
    /// <summary>
    /// The size of the font.
    /// </summary>
    int Size { get; }

    /// <summary>
    /// Measures the dimensions of the given text when rendered with this sized font.
    /// </summary>
    /// <param name="text">The text to measure.</param>
    /// <returns>A Vector2 representing the dimensions of the given text.</returns>
    Vector2 Measure(string text);
}