using Vivyd.Graphics;

namespace Vivyd.Rendering;

/// <summary>
/// The default colored mesh material.
/// Applicable to meshes where each vertex is assigned a color through <see cref="VertexPositionColor"/>.
/// </summary>
public record ColoredMeshMaterial(IVertexShader VertexShader, IFragmentShader FragmentShader) : MeshMaterial<VertexPositionColor>(VertexShader, FragmentShader)
{
    public override void Bind()
    { }

    public override void BindTransform(Matrix4 transform)
    {
        VertexShader.SetParameters(transform);
    }
}