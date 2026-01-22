using Vivyd.DemoUtils;
using Vivyd.ECS;
using Vivyd.ECS.Scenes;
using Vivyd.ECS.Standard;
using Vivyd.ECS.Standard.Systems;
using Vivyd.ECS.Systems;
using Vivyd.Spritesheets.ECS.Components;
using Vivyd.Spritesheets;
using Vivyd.StandardGame;

namespace Vivyd.Spaceship;

public class StartCutscene : Scene
{
    float skyOffset;
    public StartCutscene(float skyOffset)
    {
        this.skyOffset = skyOffset;
    }

    public override void Initialize(StandardRootPhase RootPhase)
    {
        RootPhase.StartPhase
            .Add(new CameraSpawnerSystem())
            .Add(new SkySpawnerSystem(skyOffset))
            .Add(new CutsceneStartSystem())
            ;

        RootPhase.UpdatePhase
            .Add(new FullscreenToggleSystem())
            .Add(new CutscenceSystem())
            .Add(new SkyScrollSystem())
            ;

        RootPhase.DrawPhase
            .Add(new SpritesheetDrawSystem())
            ;
    }
}

public class CutsceneStartSystem : EntitySystem
{
    public override void Execute()
    {
        SpawnNew()
            .Add(new Transform(new Vector2(0, WorldSettings.WORLD_HEIGHT / 2f + 16f)))
            .Add(new Spritesheet(new SpritesheetTexture(Services.Get<IAssetBundle>().Get<ITextureAtlas<int>>("ship")!, 1), 0))
            .Add(new LayerComponent(Services.GetLayer("player")))
            .Add(new Spaceship())
            ;
    }
}

public class CutscenceSystem : EntitySystem
{
    With<GlobalSkyOffset> skyOffset = new();
    With<Transform, Spaceship> spaceship = new();

    float elapsed;

    public override void Execute()
    {
        var dt = Services.Get<Time>().DeltaTime;
        elapsed += dt;

        var skyPos = GetEntities(skyOffset)[0].Get(skyOffset);

        if (elapsed > 3)
        {
            Services.Get<ISceneManager>().Load(new SpaceshipScene(skyPos.Offset));
            return;
        }

        skyPos.Speed = elapsed switch
        {
            < 1 => 1 + 14 * elapsed,
            > 2 => 1 + 14 * (3 - elapsed),
            _ => 15
        };

        // v(t) = 14*80t + 80
        // y(t) = 14*80/2 * t*t + 80 * t
        // y(t) = 9 * 2 * 32 + 16
        // t = (sqrt(1041/5) - 1) / 14

        var expected = (MathF.Sqrt(1041 / 5) - 1) / 14;
        if (elapsed > 3 - expected) {
            var t = (1 - (elapsed - 2));
            GetEntities(spaceship)[0].Get<Transform>().Position.Y = 14 * 80 / 2 * t * t + 80 * t;
        }
    }
}