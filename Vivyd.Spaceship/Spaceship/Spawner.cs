using Vivyd.ECS.Standard;
using Vivyd.ECS.Systems;
using Vivyd.Spritesheets.ECS.Components;
using Vivyd.Spritesheets;
using Vivyd.StandardGame;

namespace Vivyd.Spaceship;

public class ShipSpawnerSystem : EntitySystem
{
    public override void Execute()
    {
        const float HITBOX_SIZE = 25;

        SpawnNew()
            .Add(new Transform(Vector2.Zero))
            .Add(new Hitbox(new(-0.5f * HITBOX_SIZE, -0.5f * HITBOX_SIZE, 1 * HITBOX_SIZE, 1 * HITBOX_SIZE)))
            .Add(new Spritesheet(new SpritesheetTexture(Services.Get<IAssetBundle>().Get<ITextureAtlas<int>>("ship")!, 1), 0))
            .Add(new LayerComponent(Services.GetLayer("player")))
            .Add(new SpritesheetAnimation(0.1f))
            .Add(new Movement(200f))
            .Add(new KeyboardController())
            .Add(new HorizontalTilt(0, 2f, 0.5f, 0.9f))
            .Add(new ConstrainedToVisibleArea())
            .Add(new FireRate(0.1f))
            .Add(new Spaceship())
            ;
    }
}
