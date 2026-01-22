namespace Vivyd.Rendering.SpriteRendering.QuadInfo;

public readonly struct QuadBatchId : IEquatable<QuadBatchId>
{
    public readonly ISpriteTexture texture;
    public readonly ISpriteMaterial material;

    public QuadBatchId(ISpriteTexture texture, ISpriteMaterial material)
    {
        this.texture = texture;
        this.material = material;
    }

    public bool Equals(QuadBatchId other) => texture.Id == other.texture.Id && material.Id == other.material.Id;

    public override bool Equals(object? obj) => obj is QuadBatchId other && Equals(other);

    public override int GetHashCode() => HashCode.Combine(texture.Id, material.Id);
}