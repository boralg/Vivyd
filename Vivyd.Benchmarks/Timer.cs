using Vivyd.ECS;

namespace Vivyd.Benchmarks;

public record Timer(float CurrentTime = 0) : Component
{
    public float CurrentTime = CurrentTime;
}