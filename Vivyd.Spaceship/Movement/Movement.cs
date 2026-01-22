using Vivyd.ECS;

namespace Vivyd.Spaceship;

public record Movement(float Speed) : Component
{
    public float Speed = Speed;
}