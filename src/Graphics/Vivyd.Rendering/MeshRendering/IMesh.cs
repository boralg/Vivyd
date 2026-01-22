using Vivyd.Graphics;

namespace Vivyd.Rendering.MeshRendering;

/// <summary>
/// Represents an indexable mesh.
/// </summary>
public interface IMesh : IAssetId<int>
{
    /// <summary>
    /// Indicates whether the mesh is indexed.
    /// </summary>
    bool IsIndexed { get; }

    /// <summary>
    /// Binds the mesh to the specified graphics pipeline.
    /// </summary>
    /// <param name="graphicsPipeline">The graphics pipeline to bind the mesh to.</param>
    /// <returns>The bound graphics pipeline.</returns>
    GraphicsPipeline Bind(GraphicsPipeline graphicsPipeline);
}

/// <summary>
/// A mesh, consisting of a collection of vertices of a given type, and, optionally, indices.
/// </summary>
/// <typeparam name="T">The vertex data type.</typeparam>
public interface IMesh<T> : IMesh where T : unmanaged
{
    /// <summary>
    /// The vertex data of the mesh.
    /// </summary>
    Span<T> Vertices { get; set; }

    /// <summary>
    /// The index data of the mesh.
    /// </summary>
    Span<ushort> Indices { get; set; }
}