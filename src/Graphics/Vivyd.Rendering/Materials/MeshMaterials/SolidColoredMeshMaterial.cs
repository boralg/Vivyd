using Vivyd.Graphics;

namespace Vivyd.Rendering;

/// <summary>
/// Solid-colored mesh material.
/// Colors all vertices the same specified color.
/// </summary>
public record SolidColoredMeshMaterial(IVertexShader VertexShader, IFragmentShader FragmentShader, Color Color) :
    MeshMaterial<VertexPosition>(VertexShader, FragmentShader)
{
    public Color Color { get; set; } = Color;

    public override void Bind()
    {
        FragmentShader.SetParameters(Color.ToColor4());
    }

    public override void BindTransform(Matrix4 transform)
    {
        VertexShader.SetParameters(transform);
    }
}