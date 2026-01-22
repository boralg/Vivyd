namespace Vivyd.Graphics;

/// <summary>
/// Represents a fragment shader, which is responsible for shading pixels of a graphics primitive.
/// </summary>
public interface IFragmentShader : IShader
{
    /// <summary>
    /// Sets a texture for the shader to sample from.
    /// </summary>
    /// <param name="texture">The texture to set.</param>
    /// <param name="slot">The texture slot to bind the texture to. Defaults to 0.</param>
    void SetTexture(ITexture texture, int slot = 0);

    /// <summary>
    /// Sets a texture sampler for the shader to use.
    /// </summary>
    /// <param name="textureSampler">The texture sampler to set.</param>
    /// <param name="slot">The texture slot to bind the sampler to. Defaults to 0.</param>
    void SetTextureSampler(TextureSampler textureSampler, int slot = 0);
}