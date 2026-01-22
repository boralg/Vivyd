using Vivyd.ECS;

namespace Vivyd.Benchmarks;

public record SineWaveMovement(Vector2 StartingPosition, float Magnitude, float Speed, float TimeOffset) : Component
{
    public Vector2 StartingPosition = StartingPosition;
    public float Magnitude = Magnitude;
    public float Speed = Speed;
    public float TimeOffset = TimeOffset;
}