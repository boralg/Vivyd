namespace Vivyd.Graphics;

/// <summary>
/// Represents a vertex buffer.
/// </summary>
public interface IVertexBuffer : IGraphicsBuffer { }

/// <summary>
/// Represents a typed vertex buffer.
/// </summary>
public interface IVertexBuffer<T> : IVertexBuffer, IGraphicsBuffer<T> where T : unmanaged { }