using Vivyd.AssetSerializers;
using Vivyd.ECS;
using Vivyd.ECS.Standard;
using Vivyd.ECS.Systems;

namespace Vivyd.Benchmarks;

abstract class BenchmarkSummarySystem : EntitySystem
{
    protected View View = ViewEntities.All.With<BenchmarkSummary>().Create();
}

class BenchmarkSummaryAppenderSystem : BenchmarkSummarySystem
{
    View spriteView = ViewEntities.All.With<Sprite>().Create();
    public override void Execute()
    {
        int numSprites = GetEntities(spriteView).Length;
        float fps = 1 / Services.Get<Time>().DeltaTime;

        foreach (var entity in GetEntities(View))
        {
            entity.Get<BenchmarkSummary>().Records.Add(numSprites, fps);
        }
    }
}

class BenchmarkSummarySaveSystem : BenchmarkSummarySystem
{
    public override void Execute()
    {
        var entities = GetEntities(View);
        for (int i = 0; i < entities.Length; i++)
        {
            var summary = entities[0].Get<BenchmarkSummary>();
            Services.Get<IDataFileSerializer>().Save($"benchmark-{i}.txt", summary.Records);
        }
    }
}