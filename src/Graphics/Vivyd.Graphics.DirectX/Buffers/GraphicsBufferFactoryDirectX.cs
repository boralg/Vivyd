using SharpDX.Direct3D11;

namespace Vivyd.Graphics.DirectX.Buffers;

/// <inheritdoc cref="IGraphicsBufferFactory"/>
public class GraphicsBufferFactoryDirectX : IGraphicsBufferFactory
{
    Device device;

    public GraphicsBufferFactoryDirectX(Device device)
    {
        this.device = device;
    }

    public IVertexBuffer<T> CreateStaticVertexBuffer<T>(ReadOnlySpan<T> vertices) where T : unmanaged =>
        new VertexBufferDirectX<T>(device, vertices, false);
    public IIndexBuffer<ushort> CreateStaticIndexBuffer(ReadOnlySpan<ushort> indices) =>
        new IndexBufferDirectX<ushort>(device, indices, false);
    public IShaderStorageBuffer<T> CreateStaticShaderStorageBuffer<T>(ReadOnlySpan<T> data) where T : unmanaged => 
        new ShaderStorageBufferDirectX<T>(device, data, false);

    public IVertexBuffer<T> CreateDynamicVertexBuffer<T>(ReadOnlySpan<T> vertices) where T : unmanaged =>
        new VertexBufferDirectX<T>(device, vertices, true);
    public IIndexBuffer<ushort> CreateDynamicIndexBuffer(ReadOnlySpan<ushort> indices) =>
        new IndexBufferDirectX<ushort>(device, indices, true);
    public IShaderStorageBuffer<T> CreateDynamicShaderStorageBuffer<T>(ReadOnlySpan<T> data) where T : unmanaged =>
        new ShaderStorageBufferDirectX<T>(device, data, true);

    public IVertexBuffer<T> CreateDynamicVertexBuffer<T>(int capacity) where T : unmanaged =>
        new VertexBufferDirectX<T>(device, new T[capacity], true);
    public IIndexBuffer<ushort> CreateDynamicIndexBuffer(int capacity) =>
        new IndexBufferDirectX<ushort>(device, new ushort[capacity], true);
    public IShaderStorageBuffer<T> CreateDynamicShaderStorageBuffer<T>(int capacity) where T : unmanaged =>
        new ShaderStorageBufferDirectX<T>(device, new T[capacity], true);
}