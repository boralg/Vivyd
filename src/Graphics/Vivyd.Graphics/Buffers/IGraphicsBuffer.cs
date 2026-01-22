namespace Vivyd.Graphics;

/// <summary>
/// A contiguous segment of memory stored on the GPU.
/// </summary>
public interface IGraphicsBuffer : IAssetId<int>, IDisposable
{
    /// <summary>
    /// The size of the buffer.
    /// </summary>
    int Size { get; }

    /// <summary>
    /// Indicates whether the buffer is dynamic.
    /// </summary>
    bool IsDynamic { get; }

    /// <summary>
    /// The capacity of the buffer.
    /// </summary>
    int Capacity { get; }
}

/// <summary>
/// Represents a contiguous segment of memory, filled with elements of a given type, stored on the GPU.
/// </summary>
public interface IGraphicsBuffer<T> : IGraphicsBuffer where T : unmanaged
{
    /// <summary>
    /// Fills the buffer with the provided data.
    /// </summary>
    void Fill(ReadOnlySpan<T> data);

    /// <summary>
    /// Fills the buffer with the provided data starting at the specified index.
    /// </summary>
    void Fill(ReadOnlySpan<T> data, int start);

    /// <summary>
    /// Fills the buffer using the provided fill action.
    /// </summary>
    void Fill(SpanAction<T> fillAction);
}