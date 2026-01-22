namespace Vivyd;

/// <summary>
/// Represents an asset identifier with static methods for generating unique identifiers.
/// </summary>
public interface IAssetId
{
    private static int nextId = 0;

    /// <summary>
    /// Generates a unique integer identifier.
    /// </summary>
    /// <returns>A unique integer identifier.</returns>
    public static int GetInt() => nextId++;

    /// <summary>
    /// Generates a unique GUID identifier.
    /// </summary>
    /// <returns>A unique GUID identifier.</returns>
    public static Guid GetGuid() => Guid.NewGuid();
}

/// <summary>
/// Represents an asset identifier of a specific type.
/// </summary>
/// <typeparam name="T">The type of the identifier, must be a value type and implement IEquatable.</typeparam>
public interface IAssetId<out T> : IAssetId where T : struct, IEquatable<T>
{
    /// <summary>
    /// The identifier of the asset.
    /// </summary>
    T Id { get; }
}