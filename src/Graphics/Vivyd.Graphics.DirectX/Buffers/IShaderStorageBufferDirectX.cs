using SharpDX.Direct3D11;

namespace Vivyd.Graphics.DirectX.Buffers;

/// <inheritdoc />
public interface IShaderStorageBufferDirectX : IShaderStorageBuffer
{
    ShaderResourceView View { get; }
}