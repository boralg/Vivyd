using Vivyd.ECS.Systems;
using Vivyd.Spritesheets.ECS.Components;

namespace Vivyd.ECS.Standard.Systems;

/// <summary>
/// System responsible for animating spritesheets, advancing the displayed slice after a specified delay, repeating after the last slice.
/// </summary>
public class SpritesheetAnimationSystem : EntitySystem
{
    View animation = ViewEntities.All.With<Spritesheet, SpritesheetAnimation>().Create();

    public override void Execute()
    {
        foreach (var entity in GetEntities(animation))
        {
            var (sheet, animation) = entity.Get<Spritesheet, SpritesheetAnimation>();

            animation.Elapsed += Services.Get<Time>().DeltaTime;
            animation.Elapsed %= sheet.SpritesheetTexture.Atlas.SliceCount * animation.Delay;

            sheet.ActiveSlice = (int)(animation.Elapsed / animation.Delay);
        }
    }
}