namespace Vivyd.Graphics;

/// <summary>
/// Represents a texture with an asset ID and provides disposable functionality.
/// </summary>
public interface ITexture : IAssetId<int>, IDisposable
{
    /// <summary>
    /// The width of the texture.
    /// </summary>
    int Width { get; }

    /// <summary>
    /// The height of the texture.
    /// </summary>
    int Height { get; }
}