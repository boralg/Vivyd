namespace Vivyd.Rendering.MeshRendering;

/// <summary>
/// Represents an interface for creating meshes.
/// </summary>
public interface IMeshFactory
{
    /// <summary>
    /// Creates a mesh with the specified vertices.
    /// </summary>
    /// <typeparam name="T">The vertex data type.</typeparam>
    /// <param name="vertices">The vertex data for the mesh.</param>
    /// <returns>The created mesh.</returns>
    IMesh<T> Create<T>(Span<T> vertices) where T : unmanaged;

    /// <summary>
    /// Creates a mesh with the specified vertices and indices.
    /// </summary>
    /// <typeparam name="T">The vertex data type.</typeparam>
    /// <param name="vertices">The vertex data for the mesh.</param>
    /// <param name="indices">The index data for the mesh.</param>
    /// <returns>The created mesh.</returns>
    IMesh<T> Create<T>(Span<T> vertices, Span<ushort> indices) where T : unmanaged;
}