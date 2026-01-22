using Vivyd.ECS;
using Vivyd.ECS.Scenes;
using Vivyd.ECS.Standard;
using Vivyd.ECS.Systems;
using Vivyd.Graphics;
using Vivyd.Rendering;
using Vivyd.Rendering.SpriteRendering;

namespace Vivyd.Benchmarks;

public class SpriteBenchmarkScene : Scene
{
    public override void Initialize(StandardRootPhase RootPhase)
    {
        RootPhase.StartPhase
            .Add(new CameraSpawnerSystem())
            .Add(new SpriteSpawnerSystem())
            .Add(new TimerSpawnerSystem())
            .Add(new BenchmarkSummarySpawnerSystem());

        TimerPhase expandTimerPhase = new(RootPhase.World, "expandTimer", 10);
        expandTimerPhase
            .Add(new FpsPrinterSystem())
            .Add(new BenchmarkSummaryAppenderSystem())
            .Add(new TimerResetSystem("expandTimer"))
            .Add(new SpriteSpawnerSystem());

        TimerPhase summaryTimerPhase = new(RootPhase.World, "summaryTimer", 1000);
        summaryTimerPhase
            .Add(new BenchmarkSummarySaveSystem())
            .Add(new GameCloseSystem());

        RootPhase.UpdatePhase
            //.Add(new TimerSystem())
            .Add(new SineWaveMovementSystem())
            //.Add(expandTimerPhase)
            .Add(summaryTimerPhase);
    }

    class SpriteSpawnerSystem : EntitySystem
    {
        public override void Execute()
        {
            Random random = new();
            CircleFactory circleFactory = new(Services.Get<ITextureFactory>());
            var circleSprite = new SpriteTexture(circleFactory.Create(20, 
                //new((float)random.NextDouble(), (float)random.NextDouble(), (float)random.NextDouble(), 0.2f)
                new(Color.Red.ToVector3(), 0.2f)
                ), 1);


            for (int i = 0; i < 1000; i++)
            {
                var position = new Vector2(RandomX(), RandomY());

                SpawnNew()
                    .Add(new Transform(position))
                    .Add(new Sprite(circleSprite))
                    .Add(new LayerComponent(Services.Get<ILayerStack>().Get("layer1")))
                    .Add(new SineWaveMovement(position, 100 * (float)random.NextDouble(),
                        2.5f * (float)random.NextDouble(), (float)random.NextDouble()));
            }

            float RandomX() => (float)(random.NextDouble() - 0.5) * 1280;
            float RandomY() => (float)(random.NextDouble() - 0.5) * 720;
        }
    }

    class TimerSpawnerSystem : EntitySystem
    {
        public override void Execute()
        {
            SpawnNew().Add(new Timer()).AddTag("expandTimer");
            SpawnNew().Add(new Timer()).AddTag("summaryTimer");
        }
    }

    class BenchmarkSummarySpawnerSystem : EntitySystem
    {
        public override void Execute()
        {
            SpawnNew().Add(new BenchmarkSummary());
        }
    }

    class FpsPrinterSystem : EntitySystem
    {
        View spriteView = ViewEntities.All.With<Sprite>().Create();

        public override void Execute()
        {
            Console.WriteLine($"{GetEntities(spriteView).Length} entities: {1 / Services.Get<Time>().DeltaTime} frames per second.");
        }
    }

    class GameCloseSystem : EntitySystem
    {
        public override void Execute()
        {
            App.Close();
        }
    }
}