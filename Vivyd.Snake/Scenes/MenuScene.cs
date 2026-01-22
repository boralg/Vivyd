using Vivyd.DemoUtils;
using Vivyd.ECS.Scenes;
using Vivyd.ECS.Standard;

namespace Vivyd.Snake;

public class MenuScene : Scene
{
    public override void Initialize(StandardRootPhase RootPhase)
    {
        RootPhase.StartPhase
            .Add(new AssetLoaderSystem())
            .Add(new CameraSpawnerSystem())
            .Add(new GroundSpawnerSystem())
            .Add(new TitleTextSpawnerSystem())
            .Add(new PressStartTextSpawnerSystem())
            ;

        RootPhase.UpdatePhase
            .Add(new FullscreenToggleSystem())
            .Add(new GameExitSystem())
            .Add(new GameStartSystem())
            ;
    }
}