using Vivyd.ECS;
using Vivyd.ECS.Standard;
using Vivyd.ECS.Systems;

namespace Vivyd.Snake;

public class BreadcrumbSnakeAlignerSystem : EntitySystem
{
    With<Transform, DiscretePosition, SnakePart> snakePart = new();
    With<BreadcrumbMap> map = new();
        
    public override void Execute()
    {
        var maps = GetEntities(map);

        foreach (var e in GetEntities(snakePart))
        {
            var (transform, position, part) = e.Get(snakePart);
            Direction direction;

            if (part is SnakeHead) direction = e.Get<DirectionalMovement>().CurrentDirection;
            else direction = maps[0].Get<BreadcrumbMap>().Map[position.X, position.Y];
            
            transform.Rotation = direction switch
            {
                Direction.Right => 0,
                Direction.Up => 1,
                Direction.Left => 2,
                Direction.Down => 3,
            } * MathUtil.PiOverTwo;

            if (part is SnakeBody)
            {
                var curDir = e.Get<DirectionalMovement>().CurrentDirection;
                var sprite = e.Get<SnakeBodySprite>();

                if (curDir == direction)
                    sprite.SwitchToStraight();
                else
                {
                    switch (curDir, direction) 
                    {
                        case (Direction.Up, Direction.Left) or (Direction.Left, Direction.Down) or
                        (Direction.Down, Direction.Right) or (Direction.Right, Direction.Up): //CCW
                            sprite.SwitchToCorner2();
                            break;
                        default: //CW
                            sprite.SwitchToCorner1();
                            break;
                    }
                }
            }
        }
    }
}