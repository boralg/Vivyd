namespace Vivyd.Assets;

/// <summary>
/// Compares two assets of the same type by their identifier for equality.
/// </summary>
/// <typeparam name="TAsset">The type of the assets to compare.</typeparam>
/// <typeparam name="TId">The type of the asset identifier.</typeparam>
public class SameAssetId<TAsset, TId> : EqualityComparer<TAsset>
where TAsset : IAssetId<TId>
where TId : struct, IEquatable<TId>
{
    public override bool Equals(TAsset? x, TAsset? y) => x!.Id.Equals(y!.Id);
    public override int GetHashCode(TAsset obj) => obj.Id.GetHashCode();
}

/// <summary>
/// Compares two pairs of assets with the same identifier type for equality.
/// </summary>
/// <typeparam name="TAsset1">The type of the first assets to compare.</typeparam>
/// <typeparam name="TAsset2">The type of the second assets to compare.</typeparam>
/// <typeparam name="TId">The type of the asset identifier.</typeparam>
public class SameAssetId<TAsset1, TAsset2, TId> : EqualityComparer<(TAsset1, TAsset2)>
where TAsset1 : IAssetId<TId>
where TAsset2 : IAssetId<TId>
where TId : struct, IEquatable<TId>
{
    public override bool Equals((TAsset1, TAsset2) x, (TAsset1, TAsset2) y) => x.Item1.Id.Equals(y.Item1.Id) &&
    x.Item2.Id.Equals(y.Item2.Id);
    public override int GetHashCode((TAsset1, TAsset2) obj) =>
    HashCode.Combine(obj.Item1.GetHashCode(), obj.Item2.GetHashCode());
}