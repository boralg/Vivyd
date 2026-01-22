using Vivyd.ECS.Systems;
using Vivyd.ECS;
using Vivyd.ECS.Standard;
using Vivyd.Graphics;

namespace Vivyd.Spaceship;

public record CanHit<T> : Component where T : Component;
public record Hitbox(RectangleF Bounds) : Component
{
    public static Hitbox FromTexture(ITexture texture) 
    {
        var halfExtents = new Vector2(texture.Width, texture.Width) / 2;
        return new(new RectangleF(halfExtents, -halfExtents));
    }
}

public class DestroyOnHitPhase<T> : Phase<OnDestroySystem> where T : Component
{
    With<Transform, Hitbox, CanHit<T>> canHit = new();
    With<Transform, Hitbox, T> hittable = new();

    public override void Execute()
    {
        foreach (var e in GetEntities(canHit))
        {
            foreach (var h in GetEntities(hittable))
            {
                if (GetBounds(e).Intersects(GetBounds(h)))
                {
                    h.Destroy();
                    e.Destroy();

                    foreach (var system in Systems)
                        system.Execute(h);

                    break;
                }
            }
        }
    }

    RectangleF GetBounds(Entity e)
    {
        var (transform, hitbox, _) = e.Get(canHit);
        var bounds = hitbox.Bounds;
        bounds.Offset(transform.Position);

        return bounds;
    }
}