using Vivyd.Graphics;

namespace Vivyd.Rendering;

/// <summary>
/// The default sprite material.
/// Binds a simple <see cref="ITexture"/> and a <see cref="TextureSampler"/>
/// (point-filtered and clamped by default) to its <see cref="IFragmentShader"/>.
/// </summary>
public record DefaultSpriteMaterial(IFragmentShader FragmentShader) : 
    SpriteMaterial(FragmentShader)
{
    public override void Bind() { }
}