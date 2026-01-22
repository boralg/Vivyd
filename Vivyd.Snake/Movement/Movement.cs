using Vivyd.ECS.Systems;
using Vivyd.ECS;
using Vivyd.StandardGame;
using Vivyd.DemoUtils;

namespace Vivyd.Snake;

public record MovementTickTimer(float Elapsed = 0, float Interval = 0.2f) : IntervalTimer(Elapsed, Interval);

public enum Direction { Left, Right, Up, Down }
public record DirectionalMovement(Direction CurrentDirection) : Component
{
    public Direction CurrentDirection = CurrentDirection;
}

public class DirectionalMovementSystem : EntitySystem
{
    With<DiscretePosition, DirectionalMovement> movable = new();

    public override void Execute()
    {
        foreach (var e in GetEntities(movable))
        {
            var (position, movement) = e.Get(movable);
            (int dx, int dy) = movement.CurrentDirection switch
            {
                Direction.Left => (-1, 0),
                Direction.Right => (1, 0),
                Direction.Up => (0, 1),
                Direction.Down => (0, -1),
            };

            position.X += dx;
            position.Y += dy;
        }
    }
}

public class DirectionalSteeringSystem : EntitySystem
{
    With<DirectionalController, DirectionalMovement> controller = new();

    Direction Reverse(Direction direction) => direction switch
    {
        Direction.Left => Direction.Right,
        Direction.Right => Direction.Left,
        Direction.Up => Direction.Down,
        Direction.Down => Direction.Up,
    };

    public override void Execute()
    {
        foreach (var e in GetEntities(controller))
        {
            var (controller, movement) = e.Get(this.controller);

            while (true)
            {
                var dir = controller.Get();

                if (dir is null) return;
                if (dir != movement.CurrentDirection && dir != Reverse(movement.CurrentDirection))
                {
                    movement.CurrentDirection = dir.Value;
                    Services.GetAudio("move")!.Play();

                    return;
                }
            }
        }
    }
}
