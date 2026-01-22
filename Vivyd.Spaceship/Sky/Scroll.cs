using Vivyd.ECS;
using Vivyd.ECS.Standard;
using Vivyd.ECS.Systems;

namespace Vivyd.Spaceship;

public record GlobalSkyOffset(float Offset, float Speed) : Component
{
    public float Offset = Offset;
    public float Speed = Speed;
}

public class SkyScrollSystem : EntitySystem
{
    With<GlobalSkyOffset> skyOffset = new();
    With<Transform, Sky> sky = new();

    public override void Execute()
    {
        var skyPos = GetEntities(skyOffset)[0].Get(skyOffset);
        skyPos.Offset += skyPos.Speed * Services.Get<Time>().DeltaTime;

        foreach (var e in GetEntities(sky))
        {
            var (transform, sky) = e.Get(this.sky);
            transform.Position.Y -= sky.MoveSpeed * skyPos.Speed * Services.Get<Time>().DeltaTime;

            var height = e.Get<Sprite>().Texture.Height;
            while (transform.Position.Y <= -height)
            {
                transform.Position.Y += height * (sky.NumRepeat + 1);
            }
        }
    }
}