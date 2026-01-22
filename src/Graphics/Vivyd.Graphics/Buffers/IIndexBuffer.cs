namespace Vivyd.Graphics;

/// <summary>
/// Represents an index buffer.
/// </summary>
public interface IIndexBuffer : IGraphicsBuffer { }

/// <summary>
/// Represents a typed index buffer.
/// </summary>
public interface IIndexBuffer<T> : IIndexBuffer, IGraphicsBuffer<T> where T : unmanaged { }
