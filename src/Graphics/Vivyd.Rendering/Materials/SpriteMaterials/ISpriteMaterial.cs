using Vivyd.Graphics;
using Vivyd.Rendering.SpriteRendering;

namespace Vivyd.Rendering;

/// <summary>
/// A sprite material that can be applied to a sprite during rendering.
/// </summary>
public interface ISpriteMaterial : IMaterial
{
    /// <summary>
    /// The <see cref="IFragmentShader"/> used by the material.
    /// </summary>
    IFragmentShader FragmentShader { get; }

    /// <summary>
    /// The <see cref="TextureSampler"/> used to sample the <see cref="ISpriteTexture"/>.
    /// </summary>
    TextureSampler TextureSampler { get; set; }

    /// <summary>
    /// Binds the specified <see cref="ITexture"/> for use with the material.
    /// </summary>
    /// <param name="texture">The texture to bind.</param>
    void BindTexture(ITexture texture);
}
