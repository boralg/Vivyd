using Vivyd.Graphics;

namespace Vivyd.Rendering;

/// <summary>
/// Represents a material that can be applied to a mesh during rendering.
/// </summary>
public interface IMeshMaterial : IMaterial
{
    /// <summary>
    /// The <see cref="IVertexShader"/> used by the material.
    /// </summary>
    IVertexShader VertexShader { get; }

    /// <summary>
    /// The <see cref="IFragmentShader"/> used by the material.
    /// </summary>
    IFragmentShader FragmentShader { get; }

    /// <summary>
    /// Binds the specified transformation matrix for use with the material.
    /// </summary>
    /// <param name="transform">The transform to bind.</param>
    void BindTransform(Matrix4 transform);
}

/// <summary>
/// Represents a material that can be applied to a typed mesh during rendering.
/// </summary>
public interface IMeshMaterial<T> : IMeshMaterial where T : unmanaged
{ }