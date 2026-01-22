using Vivyd.ECS.Standard;
using Vivyd.ECS.Systems;
using Vivyd.ECS;

namespace Vivyd.Spaceship;

public record DesiredDirection(Vector2 Direction, float TurningSpeed) : Component
{
    public Vector2 Direction = Direction;
    public float TurningSpeed = TurningSpeed;
}

public record FacingTowards(Transform Target) : Component;
public record Separating(float Range) : Component;

public class FacingTowardsSystem : EntitySystem
{
    With<Transform, DesiredDirection, FacingTowards> facingTowards = new();
    public override void Execute()
    {
        foreach (var e in GetEntities(facingTowards))
        {
            var (transform, dir, facing) = e.Get(facingTowards);
            dir.Direction += Vector2.Normalize(facing.Target.Position - transform.Position);
        }
    }
}

public class SeparationSystem : EntitySystem
{
    With<Transform, DesiredDirection, Separating> separating = new();
    public override void Execute()
    {
        var entities = GetEntities(separating);
        foreach (var e in entities)
        {
            var (transform, dir, sep) = e.Get(separating);

            var newDir = Vector2.Zero;
            foreach (var e2 in entities)
            {
                if (e2.Id == e.Id) continue;

                var diff = transform.Position - e2.Get<Transform>().Position;
                var dist = diff.Length();

                if (dist > sep.Range) continue;

                newDir += diff / (dist * dist);
            }

            if (newDir.Length() > 0.001f)
                dir.Direction += Vector2.Normalize(newDir) * 0.75f;
        }
    }
}

public class DesiredDirectionPhase : Phase<EntitySystem>
{
    With<Transform, DesiredDirection> desiredDirection = new();

    public override void Execute()
    {
        foreach (var e in GetEntities(desiredDirection))
        {
            e.Get<DesiredDirection>().Direction *= 0;
        }

        foreach (var system in Systems)
            system.Execute();

        foreach (var e in GetEntities(desiredDirection))
        {
            var (transform, dir) = e.Get(desiredDirection);
            var targetRotation = MathF.Atan2(dir.Direction.Y, dir.Direction.X);

            var diff = MathUtil.AngleDistance(transform.Rotation, targetRotation);
            var turnAmount = diff * Services.Get<Time>().DeltaTime * dir.TurningSpeed;

            if (MathF.Abs(diff) < MathF.Abs(turnAmount))
                turnAmount = diff;

            transform.Rotation += turnAmount;
        }
    }
}