using Vivyd.Graphics;

namespace Vivyd.Rendering;

public abstract record MeshMaterial<T>(IVertexShader VertexShader, IFragmentShader FragmentShader) : AssetIdRecord, IMeshMaterial<T> where T : unmanaged
{
    /// <inheritdoc/>
    public abstract void Bind();

    /// <inheritdoc/>
    public abstract void BindTransform(Matrix4 transform);
}