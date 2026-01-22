using Vivyd.Rendering;
using Vivyd.Rendering.SpriteRendering;

namespace Vivyd.ECS.Standard.Systems;

/// <summary>
/// System responsible for drawing sprites.
/// </summary>
public class SpriteDrawSystem : DrawSystem
{
    List<IRenderer> activeRenderers;
    public override List<IRenderer> ActiveRenderers => activeRenderers;

    protected override void OnInitialize()
    {
        activeRenderers = new() { Services.Get<ISpriteRenderer>() };
    }

    public override void Execute(EntityCollection entities)
    {
        foreach (var entity in entities)
        {
            if (!(entity.Has<Transform>() && entity.Has<Sprite>())) continue;

            var transform = entity.Get<Transform>();
            var sprite = entity.Get<Sprite>();

            var spriteTransform = new SpriteTransform
            {
                Position = transform.Position,
                Pivot = new(0.5f, 0.5f),
                Scale = transform.Scale,
                Rotation = transform.Rotation
            };

            var material = entity.Query<SpriteMaterialComponent>();

            if (material is not null)
                Services.Get<ISpriteRenderer>().Draw(sprite.Texture, spriteTransform, material.Material);
            else Services.Get<ISpriteRenderer>().Draw(sprite.Texture, spriteTransform);
        }
    }
}