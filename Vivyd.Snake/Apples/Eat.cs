using Vivyd.ECS;
using Vivyd.ECS.Systems;

namespace Vivyd.Snake;

public class AppleEatSpriteSystem : EntitySystem
{
    With<DiscretePosition, SnakeHeadSprite, SnakeHead> snakeHead = new();
    With<DiscretePosition, Apple> apple = new();

    public override void Execute()
    {
        var apples = GetEntities(apple);
        var snakeHeads = GetEntities(snakeHead);

        foreach (var e in snakeHeads)
        {
            var (pos, sprite, _) = e.Get(snakeHead);
            foreach (var apple in apples)
            {
                var applePos = apple.Get<DiscretePosition>();
                if (pos.X == applePos.X && pos.Y == applePos.Y)
                    sprite.SwitchToEat();
                else sprite.SwitchToNormal();
            }
        }
    }
}

public class AppleEatPhase : Phase<EntitySystem>
{
    With<DiscretePosition, SnakeHead> snakeHead = new();
    With<DiscretePosition, Apple> apple = new();

    public AppleEatPhase(World world) : base(world)
    {}

    public override void Execute()
    {
        var apples = GetEntities(apple);
        var snakeHeads = GetEntities(snakeHead);

        foreach (var e in snakeHeads)
        {
            var pos = e.Get<DiscretePosition>();
            foreach (var apple in apples)
            {
                var applePos = apple.Get<DiscretePosition>();
                if (pos.X == applePos.X && pos.Y == applePos.Y)
                {
                    apple.Destroy();
                    base.Execute();
                }
            }
        }
    }
}
