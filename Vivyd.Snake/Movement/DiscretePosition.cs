
using Vivyd.ECS;
using Vivyd.ECS.Standard;
using Vivyd.ECS.Systems;

namespace Vivyd.Snake;

public record DiscretePosition(int X, int Y) : Component
{
    public int X = X, Y = Y;

    public Vector2 ToPosition() =>
        new Vector2(X, Y) * WorldSettings.TILE_SIZE -
        Vector2.One * (WorldSettings.TILE_SIZE * WorldSettings.MAP_SIZE / 2 - WorldSettings.TILE_SIZE / 2);
}

public class DiscretePositionToTransformSystem : EntitySystem
{
    With<DiscretePosition, Transform> entities = new();

    public override void Execute()
    {
        foreach (var e in GetEntities(entities))
        {
            var pos = e.Get<DiscretePosition>();
            e.Get<Transform>().Position = pos.ToPosition();
        }
    }
}