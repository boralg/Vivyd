using Vivyd.ECS.Systems;
using Vivyd.ECS;

namespace Vivyd.Snake.Movement;

public class AutoDirectionControllerSystem : EntitySystem
{
    readonly With<DirectionalController> controller = new();
    With<SnakeHead> snakeHead = new();

    public override void Execute()
    {
        var head = GetEntities(snakeHead)[0];
        var pos = head.Get<DiscretePosition>();
        var dir = head.Get<DirectionalMovement>();

        var controller = GetEntities(this.controller)[0].Get(this.controller);

        if (pos.X == WorldSettings.MAP_SIZE - 2 && dir.CurrentDirection == Direction.Right) controller.Add(Direction.Up);
        else if (pos.X == WorldSettings.MAP_SIZE - 2 && dir.CurrentDirection == Direction.Up) controller.Add(Direction.Left);
        else if (pos.X == 1 && pos.Y == WorldSettings.MAP_SIZE - 2 && dir.CurrentDirection == Direction.Left) controller.Add(Direction.Down);
        else if (pos.X == 1 && pos.Y == 1 && dir.CurrentDirection == Direction.Down) controller.Add(Direction.Right);
        else if (pos.X == 2 && pos.Y != WorldSettings.MAP_SIZE - 2 && dir.CurrentDirection == Direction.Left) controller.Add(Direction.Up);
        else if (pos.X == 2 && dir.CurrentDirection == Direction.Up) controller.Add(Direction.Right);
    }
}