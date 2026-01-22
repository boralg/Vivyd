namespace Vivyd.Rendering.MeshRendering;

/// <summary>
/// Represents a renderer for meshes.
/// </summary>
public interface IMeshRenderer : IRenderer<IMeshRenderer>
{
    /// <summary>
    /// Draws a mesh with the specified material.
    /// </summary>
    /// <typeparam name="T">The vertex data type of the mesh.</typeparam>
    /// <param name="mesh">The mesh to draw.</param>
    /// <param name="material">The material to apply to the mesh.</param>
    void Draw<T>(IMesh<T> mesh, IMeshMaterial<T> material) where T : unmanaged;

    /// <summary>
    /// Draws a mesh with the specified material and transform.
    /// </summary>
    /// <typeparam name="T">The vertex data type of the mesh.</typeparam>
    /// <param name="mesh">The mesh to draw.</param>
    /// <param name="transform">The transform to apply to the mesh.</param>
    /// <param name="material">The material to apply to the mesh.</param>
    void Draw<T>(IMesh<T> mesh, MeshTransform transform, IMeshMaterial<T> material) where T : unmanaged;

    /// <summary>
    /// Draws a mesh with the specified material and transformation matrix.
    /// </summary>
    /// <typeparam name="T">The vertex data type of the mesh.</typeparam>
    /// <param name="mesh">The mesh to draw.</param>
    /// <param name="transform">The transformation matrix to apply to the mesh.</param>
    /// <param name="material">The material to apply to the mesh.</param>
    void Draw<T>(IMesh<T> mesh, Matrix4 transform, IMeshMaterial<T> material) where T : unmanaged;
}