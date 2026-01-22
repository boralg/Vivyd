using Vivyd.ECS.Standard;
using Vivyd.Rendering;

namespace Vivyd.ECS.Scenes;

/// <inheritdoc cref="ISceneManager"/>
public class SceneManager : ISceneManager
{
    IApp app;

    Scene? currentScene;

    World? currentWorld;
    StandardRootPhase? currentRootPhase;

    /// <summary>
    /// Creates a new SceneManager for the specified app.
    /// </summary>
    public SceneManager(IApp app)
    {
        this.app = app;
        app.Services.Add<ILayerStack>(new LayerStack());
    }

    public void Load(Scene scene)
    {
        // End previous scene
        currentRootPhase?.End();

        currentScene = scene;

        // Initialize layers
        app.Services.Get<ILayerStack>().Clear();

        // Initialize and start new scene
        currentWorld = new(app);
        currentRootPhase = new(currentWorld);

        currentScene?.Initialize(currentRootPhase);

        currentRootPhase.Start();
    }

    public void Update(Time time)
    {
        app.Services.Set(time);
        currentRootPhase?.Update();
    }

    public void Draw(Time time)
    {
        app.Services.Set(time);
        currentRootPhase?.Draw();
    }
}