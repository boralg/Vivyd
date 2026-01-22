using SharpDX.DXGI;
using Vivyd.Graphics.DirectX.Util;
using Device = SharpDX.Direct3D11.Device;

namespace Vivyd.Graphics.DirectX.Buffers;

/// <inheritdoc cref="IIndexBufferDirectX" />
public class IndexBufferDirectX<T> : GraphicsBufferDirectX<T>, IIndexBufferDirectX, IIndexBuffer<T> where T : unmanaged
{
    public IndexBufferDirectX(Device device, ReadOnlySpan<T> data, bool isDynamic) :
        base(size: data.Length,
            buffer: new(device, data.ToPtr(), GetBufferDescription(data.Length, BufferType.Index, isDynamic)),
            isDynamic: isDynamic,
            capacity: data.Length,
            deviceContext: device.ImmediateContext)
    { }

    public Format GetFormat()
    {
        if (typeof(T) == typeof(uint)) return Format.R32_UInt;
        if (typeof(T) == typeof(ushort)) return Format.R16_UInt;
        if (typeof(T) == typeof(int)) return Format.R32_SInt;
        if (typeof(T) == typeof(short)) return Format.R16_SInt;

        throw new ArgumentException("Unrecognized index type.");
    }
}