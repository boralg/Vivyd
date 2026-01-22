using SharpDX.Direct3D11;
using Vivyd.Graphics.DirectX.Util;

namespace Vivyd.Graphics.DirectX.Buffers;

/// <inheritdoc cref="IShaderStorageBufferDirectX" />
public class ShaderStorageBufferDirectX<T> : GraphicsBufferDirectX<T>, IShaderStorageBufferDirectX, IShaderStorageBuffer<T> where T : unmanaged
{
    public ShaderResourceView View { get; }

    public ShaderStorageBufferDirectX(Device device, ReadOnlySpan<T> data, bool isDynamic) :
    base(size: data.Length,
        buffer: new(device, data.ToPtr(), GetBufferDescription(data.Length, BufferType.ShaderStorage, isDynamic)),
        isDynamic: isDynamic,
        capacity: data.Length,
        deviceContext: device.ImmediateContext)
    {
        ShaderResourceViewDescription ssbd = new()
        {
            Format = SharpDX.DXGI.Format.Unknown,
            Dimension = SharpDX.Direct3D.ShaderResourceViewDimension.Buffer
        };
        ssbd.Buffer.FirstElement = 0;
        ssbd.Buffer.ElementCount = data.Length;

        View = new(device, Buffer, ssbd);
    }
}