using SharpDX.Direct3D11;
using Vivyd.Graphics.DirectX.Util;
namespace Vivyd.Graphics.DirectX.Buffers;

/// <inheritdoc cref="IVertexBufferDirectX" />
public class VertexBufferDirectX<T> : GraphicsBufferDirectX<T>, IVertexBufferDirectX, IVertexBuffer<T> where T : unmanaged
{
    public InputElement[] InputElements { get; }

    public VertexBufferDirectX(Device device, ReadOnlySpan<T> data, bool isDynamic) :
        base(size: data.Length,
            buffer: new(device, data.ToPtr(), GetBufferDescription(data.Length, BufferType.Vertex, isDynamic)),
            isDynamic: isDynamic,
            capacity: data.Length,
            deviceContext: device.ImmediateContext)
    {
        InputElements = VertexInputLayoutProvider.OfType(typeof(T));
    }
}