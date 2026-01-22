using Vivyd.ECS;

namespace Vivyd.Benchmarks;

public record BenchmarkSummary : Component
{
    public Dictionary<int, float> Records = new();
}