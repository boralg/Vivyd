using Vivyd.Graphics;

namespace Vivyd.Rendering;

public abstract record SpriteMaterial(IFragmentShader FragmentShader) : AssetIdRecord, ISpriteMaterial
{
    /// <inheritdoc/>
    public TextureSampler TextureSampler { get; set; } = new();

    /// <inheritdoc/>
    public abstract void Bind();

    /// <inheritdoc/>
    public virtual void BindTexture(ITexture texture)
    {
        FragmentShader.SetTexture(texture);
        FragmentShader.SetTextureSampler(TextureSampler);
    }
}