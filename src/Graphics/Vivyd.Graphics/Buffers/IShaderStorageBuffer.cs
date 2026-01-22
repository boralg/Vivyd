namespace Vivyd.Graphics;

/// <summary>
/// Represents a shader storage buffer.
/// </summary>
public interface IShaderStorageBuffer : IGraphicsBuffer { }

/// <summary>
/// Represents a typed shader storage buffer.
/// </summary>
public interface IShaderStorageBuffer<T> : IShaderStorageBuffer, IGraphicsBuffer<T> where T : unmanaged { }
