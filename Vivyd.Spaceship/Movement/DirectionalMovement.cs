using Vivyd.ECS;
using Vivyd.ECS.Standard;
using Vivyd.ECS.Systems;

namespace Vivyd.Spaceship;

public record DirectionalMovementController(Vector2 Direction) : Component;
public class DirectionalMovementSystem : EntitySystem
{
    With<Transform, Movement, DirectionalMovementController> directionalMovement = new();
    public override void Execute()
    {
        foreach (var e in GetEntities(directionalMovement))
        {
            var (transform, movement, dirMove) = e.Get(directionalMovement);

            transform.Position += dirMove.Direction * movement.Speed * Services.Get<Time>().DeltaTime;
        }
    }
}