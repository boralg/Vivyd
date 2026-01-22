namespace Vivyd.Graphics;

/// <summary>
/// Provides methods for creating different types of graphics buffers.
/// </summary>
public interface IGraphicsBufferFactory
{
    /// <summary>
    /// Creates a static vertex buffer with the provided vertices.
    /// </summary>
    IVertexBuffer<T> CreateStaticVertexBuffer<T>(ReadOnlySpan<T> vertices) where T : unmanaged;

    /// <summary>
    /// Creates a static index buffer with the provided indices.
    /// </summary>
    IIndexBuffer<ushort> CreateStaticIndexBuffer(ReadOnlySpan<ushort> indices);

    /// <summary>
    /// Creates a static shader storage buffer with the provided data.
    /// </summary>
    IShaderStorageBuffer<T> CreateStaticShaderStorageBuffer<T>(ReadOnlySpan<T> data) where T : unmanaged;

    /// <summary>
    /// Creates a dynamic vertex buffer with the provided vertices.
    /// </summary>
    IVertexBuffer<T> CreateDynamicVertexBuffer<T>(ReadOnlySpan<T> vertices) where T : unmanaged;

    /// <summary>
    /// Creates a dynamic index buffer with the provided indices.
    /// </summary>
    IIndexBuffer<ushort> CreateDynamicIndexBuffer(ReadOnlySpan<ushort> indices);

    /// <summary>
    /// Creates a dynamic shader storage buffer with the provided data.
    /// </summary>
    IShaderStorageBuffer<T> CreateDynamicShaderStorageBuffer<T>(ReadOnlySpan<T> data) where T : unmanaged;

    /// <summary>
    /// Creates a dynamic vertex buffer with the specified capacity.
    /// </summary>
    IVertexBuffer<T> CreateDynamicVertexBuffer<T>(int capacity) where T : unmanaged;

    /// <summary>
    /// Creates a dynamic index buffer with the specified capacity.
    /// </summary>
    IIndexBuffer<ushort> CreateDynamicIndexBuffer(int capacity);

    /// <summary>
    /// Creates a dynamic shader storage buffer with the specified capacity.
    /// </summary>
    IShaderStorageBuffer<T> CreateDynamicShaderStorageBuffer<T>(int capacity) where T : unmanaged;
}
