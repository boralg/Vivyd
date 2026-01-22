using Vivyd.ECS.Standard;
using Vivyd.ECS.Systems;
using Vivyd.ECS;
using Vivyd.Rendering.SpriteRendering;
using Vivyd.StandardGame;

namespace Vivyd.Snake;

public class SnakeSpawnerSystem : EntitySystem
{
    protected Entity AddSnakeBody(Entity entity, DiscretePosition position)
    {
        return entity.Add(new Transform(position.ToPosition()))
            .Add(position)
            .Add(new SnakeBodySprite(
                new SpriteTexture(Services.GetTexture("snake_body")!),
                new SpriteTexture(Services.GetTexture("snake_body_corner1")!),
                new SpriteTexture(Services.GetTexture("snake_body_corner2")!)
                ))
            .Add(new LayerComponent(Services.GetLayer("foreground")))
            .Add(new DirectionalMovement(Direction.Right))
            .Add(new BreadcrumbFollower())
            .Add(new SnakeBody());
    }

    public override void Execute()
    {
        var pos = new DiscretePosition(4, WorldSettings.MAP_SIZE / 2);

        // head
        SpawnNew()
            .Add(new Transform(pos.ToPosition()))
            .Add(pos with { })
            .Add(new SnakeHeadSprite(
                new SpriteTexture(Services.GetTexture("snake_head")!),
                new SpriteTexture(Services.GetTexture("snake_head_eat")!)))
            .Add(new LayerComponent(Services.GetLayer("foreground2")))
            .Add(new DirectionalMovement(Direction.Right))
            .Add(new DirectionalController(2))
            .Add(new BreadcrumbSpawner())
            .Add(new SnakeHead());

        const int BODY_LENGTH = 2;

        // body
        for (int i = 1; i <= BODY_LENGTH; i++)
        {
            pos.X--;
            AddSnakeBody(SpawnNew(), pos with { });
        }

        pos.X--;
        SpawnNew()
            .Add(new Transform(pos.ToPosition()))
            .Add(pos with { })
            .Add(new Sprite(new SpriteTexture(Services.GetTexture("snake_tail")!)))
            .Add(new LayerComponent(Services.GetLayer("foreground")))
            .Add(new DirectionalMovement(Direction.Right))
            .Add(new BreadcrumbFollower())
            .Add(new SnakeTail());

        SpawnNew().Add(new BreadcrumbMap());
    }
}