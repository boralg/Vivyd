namespace Vivyd.Graphics;

/// <summary>
/// Provides methods for creating textures and render targets.
/// </summary>
public interface ITextureFactory
{
    /// <summary>
    /// Creates a texture with the specified width, height, and data.
    /// </summary>
    ITexture Create(int width, int height, ReadOnlySpan<Color> data);

    /// <summary>
    /// Creates a texture using the given color data.
    /// </summary>
    ITexture Create(Color[,] data);

    /// <summary>
    /// Creates a render target with the specified width and height.
    /// </summary>
    IRenderTarget CreateRenderTarget(int width, int height);
}