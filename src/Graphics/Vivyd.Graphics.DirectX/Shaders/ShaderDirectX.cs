using SharpDX;
using SharpDX.Direct3D11;
using Vivyd.Graphics.DirectX.Buffers;
using Buffer = SharpDX.Direct3D11.Buffer;
using Device = SharpDX.Direct3D11.Device;

namespace Vivyd.Graphics.DirectX.Shaders;

/// <inheritdoc cref="IShader"/>
public abstract class ShaderDirectX : IShader
{
    public int Id { get; } = IAssetId.GetInt();

    protected Device device;
    protected Buffer? constantBuffer;

    protected bool IsBound;
    ShaderResources<ShaderResourceView> storageBuffers;

    protected ShaderDirectX(Device device)
    {
        this.device = device;
        storageBuffers = new(ApplyResourceView);
    }

    public void SetParameters<T>(T value) where T : unmanaged
    {
        if (constantBuffer is null)
        {
            constantBuffer = new Buffer(device, Utilities.SizeOf<T>(),
                ResourceUsage.Default, BindFlags.ConstantBuffer,
                CpuAccessFlags.None, ResourceOptionFlags.None, 0);

            if (IsBound) ApplyConstantBuffer();
        }

        device.ImmediateContext.UpdateSubresource(ref value, constantBuffer);
    }

    public void SetStorageBuffer(IShaderStorageBuffer storageBuffer, int slot)
    {
        if (storageBuffer is not GraphicsBufferDirectX storageBufferDirectX)
            throw new ArgumentException(
                $"The shader storage buffer of type '{storageBuffer.GetType().Name}' is not assignable to the graphics of type '{GetType().Name}'." +
                $" Expected type is '{typeof(ShaderStorageBufferDirectX<>).Name}'.",
                nameof(storageBuffer));

        var view = ((IShaderStorageBufferDirectX)storageBufferDirectX).View;

        storageBuffers.Add(view, slot);
        if (IsBound) ApplyResourceView(view, slot);
    }

    protected abstract void ApplyConstantBuffer();
    protected abstract void ApplyResourceView(ShaderResourceView view, int slot);

    public virtual void Bind()
    {
        storageBuffers.BindAll();
        ApplyConstantBuffer();

        IsBound = true;
    }

    public virtual void Unbind() => IsBound = false;

    public virtual void Dispose()
    {
        constantBuffer?.Dispose();
    }
}