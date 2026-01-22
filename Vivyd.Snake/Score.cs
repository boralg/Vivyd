
using Vivyd.DemoUtils;
using Vivyd.ECS.Systems;
using Vivyd.ECS;

namespace Vivyd.Snake;


public class ScoreIncreaseSystem : EntitySystem
{
    With<ScoreDisplay> scoreDisplay = new();
    public override void Execute()
    {
        foreach (var display in GetEntities(scoreDisplay))
        {
            display.Get(scoreDisplay).Score += 1;
        }
    }
}