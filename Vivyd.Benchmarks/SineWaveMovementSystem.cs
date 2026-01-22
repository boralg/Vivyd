using Vivyd.ECS;
using Vivyd.ECS.Standard;
using Vivyd.ECS.Systems;

namespace Vivyd.Benchmarks;

public class SineWaveMovementSystem : EntitySystem
{
    View view = ViewEntities.All.With<Transform, SineWaveMovement>().Create();

    public override void Execute()
    {
        foreach (var entity in GetEntities(view))
        {
            var transform = entity.Get<Transform>();
            var sineWaveMovement = entity.Get<SineWaveMovement>();

            var time = Services.Get<Time>();
            time.DeltaTime = 2;

            transform.Position = sineWaveMovement.StartingPosition + Vector2.Up * sineWaveMovement.Magnitude *
                MathF.Sin((time.TotalElapsed - sineWaveMovement.TimeOffset) * sineWaveMovement.Speed);
        }
    }
}