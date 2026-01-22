using Vivyd.Rendering;
using Vivyd.Rendering.SpriteRendering;
using Vivyd.Spritesheets.ECS.Components;

namespace Vivyd.ECS.Standard.Systems;

/// <summary>
/// System responsible for drawing spritesheets.
/// </summary>
public class SpritesheetDrawSystem : DrawSystem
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
            if (!(entity.Has<Transform>() && entity.Has<Spritesheet>())) continue;

            var transform = entity.Get<Transform>();
            var sprite = entity.Get<Spritesheet>();

            var spriteTransform = new SpriteTransform
            {
                Position = transform.Position,
                Pivot = new(0.5f, 0.5f),
                Scale = transform.Scale,
                Rotation = transform.Rotation
            };

            var material = entity.Query<SpriteMaterialComponent>();

            if (material is not null)
                Services.Get<ISpriteRenderer>().Draw(sprite.SpritesheetTexture, sprite.SpritesheetTexture.Atlas.Get(sprite.ActiveSlice), spriteTransform, material.Material);
            else Services.Get<ISpriteRenderer>().Draw(sprite.SpritesheetTexture, sprite.SpritesheetTexture.Atlas.Get(sprite.ActiveSlice), spriteTransform);
        }
    }
}