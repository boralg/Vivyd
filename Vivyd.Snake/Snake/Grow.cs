using Vivyd.ECS.Systems;
using Vivyd.ECS;
using Vivyd.ECS.Standard;

namespace Vivyd.Snake;

public class SnakeGrowSystem : SnakeSpawnerSystem
{
    With<DiscretePosition, SnakeTail> snakeTail = new();

    public override void Execute()
    {
        foreach (var tail in GetEntities(snakeTail))
        {
            var tailPos = tail.Get<DiscretePosition>() with { };
            AddSnakeBody(SpawnNew(), tailPos)
                .Add(new Transform(new Vector2(float.PositiveInfinity)))
                ;

            tail.Remove<DirectionalMovement>();
        }
    }
}

public class SnakeTailUnpauseSystem : EntitySystem
{
    With<SnakeTail> snakeTail = new();

    public override void Execute()
    {
        var entities = GetEntities(snakeTail);

        foreach (var e in entities)
        {
            if (!e.Has<DirectionalMovement>())
            {
                e.Add(new DirectionalMovement(Direction.Right));
            }
        }
    }
}