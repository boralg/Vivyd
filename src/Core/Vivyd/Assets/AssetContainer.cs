namespace Vivyd;

/// <summary>
/// Represents a container for an asset with a specified identifier type. Can be used to assign a unique indentifier to an object.
/// </summary>
/// <typeparam name="TAsset">The type of the asset.</typeparam>
/// <typeparam name="TId">The type of the identifier for the asset.</typeparam>
public class AssetContainer<TAsset, TId> : IAssetId<TId> where TId : struct, IEquatable<TId>
{
    /// <summary>
    /// The asset contained.
    /// </summary>
    public TAsset Asset { get; }

    /// <summary>
    /// The identifier of the asset.
    /// </summary>
    public TId Id { get; }

    /// <summary>
    /// Initializes a new instance of the AssetContainer class with the specified asset and identifier.
    /// </summary>
    /// <param name="asset">The asset to store in the container.</param>
    /// <param name="id">The identifier for the asset.</param>
    public AssetContainer(TAsset asset, TId id)
    {
        Asset = asset;
        Id = id;
    }

    /// <summary>
    /// Converts an AssetContainer to its underlying asset.
    /// </summary>
    /// <param name="assetContainer">The AssetContainer to convert.</param>
    public static implicit operator TAsset(AssetContainer<TAsset, TId> assetContainer) => assetContainer.Asset;
}

/// <summary>
/// Represents a container for an asset with an integer identifier. Can be used to assign a unique indentifier to an object.
/// </summary>
/// <typeparam name="T">The type of the asset.</typeparam>
public class AssetContainer<T> : AssetContainer<T, int>
{
    /// <summary>
    /// Initializes a new instance of the AssetContainer class with the specified asset and an automatically generated integer identifier.
    /// </summary>
    /// <param name="asset">The asset to store in the container.</param>
    public AssetContainer(T asset) : base(asset, IAssetId.GetInt())
    { }
}