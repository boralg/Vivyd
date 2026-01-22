using Vivyd.ECS;
using Vivyd.DemoUtils;

namespace Vivyd.Spaceship;

public record WorthPoints(int Points) : Component;

public class ScoreIncreaseSystem : OnDestroySystem
{
    With<ScoreDisplay> scoreDisplay = new();

    public override void Execute(Entity entity)
    {
        foreach (var display in GetEntities(scoreDisplay))
        {
            display.Get(scoreDisplay).Score += entity.Get<WorthPoints>().Points;
        }
    }
}
