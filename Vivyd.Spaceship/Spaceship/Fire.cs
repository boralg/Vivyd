using Vivyd.ECS;
using Vivyd.ECS.Standard;
using Vivyd.Inputs.Mice;
using Vivyd.StandardGame;

namespace Vivyd.Spaceship;

public class SpaceshipFireSystem : BulletSpawnerSystem
{
    With<Transform, Spaceship, FireRate> spaceship = new();
    With<Transform, Crosshair> crosshair = new();

    public override void Execute()
    {
        if (!Services.Get<IMouse>().IsDown(Button.Left))
            return;

        var crosshair = GetEntities(this.crosshair)[0];

        foreach (var spaceship in GetEntities(this.spaceship))
        {
            if (!AddFireCooldown(spaceship.Get<FireRate>())) continue;

            SpawnBullet(spaceship.Get<Transform>().Position, crosshair.Get<Transform>().Position)
                .Add(new Sprite(playerBullet))
                .Add(new LayerComponent(Services.GetLayer("player")))
                .Add(new CanHit<Enemy>());

            //Services.GetAudio("fire")!.Play();
        }
    }
}
