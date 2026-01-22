using Vivyd.ECS;
using Vivyd.ECS.Systems;

namespace Vivyd.Snake;

public class CollisionPhase : Phase<EntitySystem>
{
    With<DiscretePosition, Solid> solid = new();
    

    public CollisionPhase(World world) : base(world)
    {}

    public override void Execute()
    {
        var entities = GetEntities(solid);
        foreach (var e1 in entities)
        {
            var pos1 = e1.Get<DiscretePosition>();
            foreach (var e2 in entities)
            {
                if (e1.Id == e2.Id) continue;

                var pos2 = e2.Get<DiscretePosition>();
                if (pos1.X == pos2.X && pos1.Y == pos2.Y)
                {
                    base.Execute();
                }
            }
        }
    }
}