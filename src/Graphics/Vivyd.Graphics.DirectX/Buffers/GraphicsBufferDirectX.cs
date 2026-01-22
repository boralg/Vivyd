using SharpDX;
using D3D11 = SharpDX.Direct3D11;

namespace Vivyd.Graphics.DirectX.Buffers;

/// <inheritdoc cref="IGraphicsBuffer"/>
public abstract class GraphicsBufferDirectX : IGraphicsBuffer
{
    public int Id { get; } = IAssetId.GetInt();

    public D3D11.Buffer Buffer { get; }
    protected D3D11.DeviceContext DeviceContext { get; }

    public int Size { get; }
    public bool IsDynamic { get; }
    public int Capacity { get; }

    public abstract int ElementSize { get; }

    protected GraphicsBufferDirectX(D3D11.Buffer buffer, int size, bool isDynamic, int capacity, D3D11.DeviceContext deviceContext)
    {
        Buffer = buffer;
        Size = size;
        IsDynamic = isDynamic;
        Capacity = capacity;
        DeviceContext = deviceContext;
    }

    public void Dispose()
    {
        Buffer.Dispose();
    }
}

/// <inheritdoc cref="IGraphicsBuffer{T}"/>
public class GraphicsBufferDirectX<T> : GraphicsBufferDirectX, IGraphicsBuffer<T> where T : unmanaged
{
    public GraphicsBufferDirectX(D3D11.Buffer buffer, int size, bool isDynamic, int capacity, D3D11.DeviceContext deviceContext) :
        base(buffer, size, isDynamic, capacity, deviceContext)
    { }

    public void Fill(ReadOnlySpan<T> data) => Fill(data, 0);

    public void Fill(ReadOnlySpan<T> data, int start)
    {
        CheckDynamic();

        var bufferSpan = MapBuffer()[start..];
        data.CopyTo(bufferSpan);
        UnmapBuffer();
    }

    public void Fill(SpanAction<T> fillAction)
    {
        CheckDynamic();

        fillAction(MapBuffer());
        UnmapBuffer();
    }

    unsafe Span<T> MapBuffer() =>
        new((void*)DeviceContext.MapSubresource(Buffer,
                0,
                D3D11.MapMode.WriteDiscard,
                D3D11.MapFlags.None)
        .DataPointer, Capacity);

    void UnmapBuffer() => DeviceContext.UnmapSubresource(Buffer, 0);

    void CheckDynamic()
    {
        if (!IsDynamic)
            throw new InvalidOperationException("Graphics buffer must be dynamic to be modified after creation.");
    }

    public enum BufferType
    {
        Vertex, Index, ShaderStorage
    }

    protected static D3D11.BufferDescription GetBufferDescription(int capacity, BufferType bufferType, bool isDynamic = false) => new(
        capacity * Utilities.SizeOf<T>(),
        !isDynamic ? D3D11.ResourceUsage.Immutable : D3D11.ResourceUsage.Dynamic,
        bufferType switch
        {
            BufferType.Vertex => D3D11.BindFlags.VertexBuffer,
            BufferType.Index => D3D11.BindFlags.IndexBuffer,
            BufferType.ShaderStorage => D3D11.BindFlags.ShaderResource,
            _ => throw new ArgumentOutOfRangeException(nameof(bufferType), bufferType, null)
        },
        !isDynamic ? D3D11.CpuAccessFlags.None : D3D11.CpuAccessFlags.Write,
        bufferType == BufferType.ShaderStorage ? D3D11.ResourceOptionFlags.BufferStructured : D3D11.ResourceOptionFlags.None,
        Utilities.SizeOf<T>());


    public override int ElementSize => Utilities.SizeOf<T>();
}