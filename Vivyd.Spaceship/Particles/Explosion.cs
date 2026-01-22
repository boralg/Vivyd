using Vivyd.ECS;
using Vivyd.Rendering.SpriteRendering;
using Vivyd.StandardGame;
using Vivyd.ECS.Standard;
using Vivyd.Rendering;

namespace Vivyd.Spaceship;

public record ExplosionParticle : Component;

public class ExplosionParticleSpawnerSystem : OnDestroySystem
{
    public override void Execute(Entity entity)
    {
        SpawnNew()
            .Add(entity.Get<Transform>() with { Rotation = 0 })
            .Add(new Sprite(new SpriteTexture(Services.GetTexture("explosion")!)))
            .Add(new LayerComponent(Services.GetLayer("enemies")))
            .Add(new DestroyAfter(0.1f))
            .Add(new ExplosionParticle());
    }
}

public class ExplosionParticlesSpawnerSystem : OnDestroySystem
{
    Random random = new();
    float intensity;

    public ExplosionParticlesSpawnerSystem(float intensity)
    {
        this.intensity = intensity;
    }

    public override void Execute(Entity entity)
    {
        for (int i = 0; i < 50; i++)
        {
            var scale = Math.Clamp((float)random.NextDouble(), 0.2f, 1f);
            var scaleFactor = MathUtil.Map(scale, 0, 1f, 1, 0.5f);

            var particle = SpawnNew()
                .Add(entity.Get<Transform>() with { Rotation = 0, Scale = Vector2.One * scale })
                .Add(new Sprite(new SpriteTexture(Services.GetTexture("explosion_particle")!)))
                .Add(new LayerComponent(Services.GetLayer("enemies")))
                .Add(new Movement(250f * scaleFactor))
                .Add(new DirectionalMovementController(Vector2.Normalize(
                    new((float)random.NextDouble() * 2 - 1, (float)random.NextDouble() * 2 - 1)))
                )
                .Add(new DestroyAfter(0.15f * scaleFactor * intensity))
                .Add(new ExplosionParticle());

            if (intensity > 2f)
            {
                particle.Add(new SpriteMaterialComponent(Services.Get<SpriteMaterials>().Tinted with { Color = Color.Orange }));
            }
        }
    }
}