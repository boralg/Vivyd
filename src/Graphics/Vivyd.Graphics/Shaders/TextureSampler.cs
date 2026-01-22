namespace Vivyd.Graphics;

/// <summary>
/// Specifies the filter mode to use when sampling a texture.
/// </summary>
public enum TextureFilterMode
{
    /// <summary>
    /// Nearest-neighbor filtering. The pixel nearest to the sampling coordinate is used.
    /// </summary>
    Point,

    /// <summary>
    /// Linear filtering. A weighted average of the 2x2 pixels nearest to the sampling coordinate is used.
    /// </summary>
    Linear
}

/// <summary>
/// Specifies how texture coordinates outside the range of [0, 1] are handled.
/// </summary>
public enum TextureAddressMode
{
    /// <summary>
    /// The texture wraps around, repeating the texture pattern.
    /// </summary>
    Wrap = 1,

    /// <summary>
    /// The texture is mirrored, flipping the texture pattern each time the texture coordinates wrap around.
    /// </summary>
    Mirror = 2,

    /// <summary>
    /// Texture coordinates outside the range of [0, 1] are clamped to the edge of the texture.
    /// </summary>
    Clamp = 3
}

/// <summary>
/// Represents a texture sampler, which determines how a texture is sampled when rendered.
/// </summary>
public record TextureSampler(
    TextureFilterMode FilterMode = TextureFilterMode.Point,
    TextureAddressMode AddressU = TextureAddressMode.Clamp,
    TextureAddressMode AddressV = TextureAddressMode.Clamp);


