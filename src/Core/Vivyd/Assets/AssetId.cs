namespace Vivyd;

/// <summary>
/// Represents an integer asset identifier.
/// </summary>
public abstract class AssetId : IAssetId<int>
{
    public int Id { get; } = IAssetId.GetInt();
}

/// <summary>
/// Represents an integer asset identifier for record classes.
/// </summary>
public abstract record AssetIdRecord() : IAssetId<int>
{
    public int Id { get; } = IAssetId.GetInt();

    protected AssetIdRecord(AssetIdRecord assetIdRecord2)
    {
        Id = IAssetId.GetInt();
    }
}