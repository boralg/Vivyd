using Vivyd.Graphics;

namespace Vivyd.Rendering;

/// <summary>
/// Textured mesh material.
/// Binds a simple <see cref="ITexture"/> and a <see cref="TextureSampler"/>
/// (point-filtered and clamped by default) to its <see cref="IFragmentShader"/>.
/// </summary>
public record TexturedMeshMaterial(IVertexShader VertexShader, IFragmentShader FragmentShader, ITexture Texture, TextureSampler TextureSampler) :
    MeshMaterial<VertexPositionTexcoord>(VertexShader, FragmentShader)
{
    public ITexture Texture { get; set; } = Texture;
    public TextureSampler TextureSampler { get; set; } = TextureSampler;

    public override void Bind()
    {
        FragmentShader.SetTexture(Texture);
        FragmentShader.SetTextureSampler(TextureSampler);
    }

    public override void BindTransform(Matrix4 transform)
    {
        VertexShader.SetParameters(transform);
    }
}