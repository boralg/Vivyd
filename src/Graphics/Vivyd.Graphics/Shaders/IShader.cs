namespace Vivyd.Graphics;

/// <summary>
/// Represents a shader, which is responsible for processing vertices or pixels of a graphics primitive.
/// </summary>
public interface IShader : IAssetId<int>, IDisposable
{
    /// <summary>
    /// Sets a parameter for the shader.
    /// </summary>
    /// <typeparam name="T">The type of the parameter.</typeparam>
    /// <param name="value">The value of the parameter.</param>
    void SetParameters<T>(T value) where T : unmanaged;

    /// <summary>
    /// Sets a storage buffer for the shader to read from or write to.
    /// </summary>
    /// <param name="storageBuffer">The storage buffer to set.</param>
    /// <param name="slot">The storage buffer slot to bind the buffer to.</param>
    void SetStorageBuffer(IShaderStorageBuffer storageBuffer, int slot);
}