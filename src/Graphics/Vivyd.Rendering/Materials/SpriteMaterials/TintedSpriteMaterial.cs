using Vivyd.Graphics;

namespace Vivyd.Rendering;

/// <summary>
/// Color-tinted sprite material.
/// Tints the <see cref="ITexture"/> bound to the <see cref="IFragmentShader"/>
/// with the specified <see cref="Color"/>
/// </summary>
public record TintedSpriteMaterial(IFragmentShader FragmentShader, Color Color) : 
    SpriteMaterial(FragmentShader)
{
    public Color Color { get; set; } = Color;

    public override void Bind()
    {
        FragmentShader.SetParameters(Color.ToColor4());
    }
}