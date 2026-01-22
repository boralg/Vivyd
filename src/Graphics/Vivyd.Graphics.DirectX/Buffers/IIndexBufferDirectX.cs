using SharpDX.DXGI;

namespace Vivyd.Graphics.DirectX.Buffers;

/// <inheritdoc />
public interface IIndexBufferDirectX : IIndexBuffer
{
    Format GetFormat();
}