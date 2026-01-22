namespace Vivyd.Graphics;

/// <summary>
/// Specifies the usage flags for a texture resource.
/// </summary>
[Flags]
public enum TextureFlags
{
    /// <summary>
    /// The texture has no special usage flags.
    /// </summary>
    None = 0,

    /// <summary>
    /// The texture will be used as a sampled texture resource.
    /// </summary>
    Sampled = 1,

    /// <summary>
    /// The texture will be used as a render target.
    /// </summary>
    RenderTarget = 2
}