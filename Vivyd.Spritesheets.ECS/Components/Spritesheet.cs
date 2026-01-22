using Vivyd.ECS.Standard;
using Vivyd.Graphics;
using Vivyd.Rendering.SpriteRendering;

namespace Vivyd.Spritesheets.ECS.Components;

public interface ISpritesheetTexture<T> : ISpriteTexture
{
    ITextureAtlas<T> Atlas { get; }
}

public record SpritesheetTexture(ITextureAtlas<int> Atlas, float PixelsPerUnit) : AssetIdRecord, ISpritesheetTexture<int>
{
    public ITextureAtlas<int> Atlas { get; } = Atlas;

    public float PixelsPerUnit { get; set; } = PixelsPerUnit;

    ITexture ISpriteTexture.Texture => Atlas.Texture;
}

public record Spritesheet(ISpritesheetTexture<int> SpritesheetTexture, int ActiveSlice) : DrawableComponent
{
    public int ActiveSlice = ActiveSlice;
}