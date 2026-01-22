namespace Vivyd.Graphics;

/// <summary>
/// Represents a method that performs an action on a Span of a specified type.
/// </summary>
/// <typeparam name="T">The type of elements in the Span.</typeparam>
/// <param name="data">The Span of elements on which to perform the action.</param>
public delegate void SpanAction<T>(Span<T> data);