using Vivyd.ECS;
using Vivyd.ECS.Standard;
using Vivyd.ECS.Systems;

namespace Vivyd.Spaceship;

public record ForwardMovementController : Component;
public class ForwardMovementSystem : EntitySystem
{
    With<Transform, Movement, ForwardMovementController> forwardMovement = new();
    public override void Execute()
    {
        foreach (var e in GetEntities(forwardMovement))
        {
            var (transform, movement, _) = e.Get(forwardMovement);

            var (s, c) = MathF.SinCos(transform.Rotation);
            transform.Position += new Vector2(c, s) * movement.Speed * Services.Get<Time>().DeltaTime;
        }
    }
}