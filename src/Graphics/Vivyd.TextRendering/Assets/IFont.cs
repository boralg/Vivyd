namespace Vivyd.TextRendering;

/// <summary>
/// Represents a font asset.
/// </summary>
public interface IFont : IAssetId<int>
{
    /// <summary>
    /// Returns a sized font instance of the specified size.
    /// </summary>
    /// <param name="size">The desired font size.</param>
    /// <returns>An instance of ISizedFont with the specified size.</returns>
    ISizedFont OfSize(int size);

    /// <summary>
    /// Measures the dimensions of the given text when rendered with the specified font size.
    /// </summary>
    /// <param name="text">The text to measure.</param>
    /// <param name="size">The font size to use for measurement.</param>
    /// <returns>A Vector2 representing the dimensions of the given text.</returns>
    Vector2 Measure(string text, int size);
}