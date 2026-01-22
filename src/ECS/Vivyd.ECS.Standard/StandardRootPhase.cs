using Vivyd.ECS.Standard.Systems;
using Vivyd.ECS.Systems;

namespace Vivyd.ECS.Standard;

/// <summary>
/// The standard root phase that manages the execution order of a default set of phases, and registers standard systems.
/// </summary>
public class StandardRootPhase
{
    /// <summary>
    /// The world that this phase belongs to.
    /// </summary>
    public World World { get; }

    /// <summary>
    /// The start phase, that runs once at scene initialization.
    /// </summary>
    public Phase<EntitySystem> StartPhase { get; }

    /// <summary>
    /// The update phase, that runs once each frame, before the draw phase.
    /// </summary>
    public Phase<EntitySystem> UpdatePhase { get; }

    /// <summary>
    /// The draw phase, that runs once each frame, after the update phase.
    /// </summary>
    public DrawPhase DrawPhase { get; }

    /// <summary>
    /// The end phase, that runs once when the current scene is finalized.
    /// </summary>
    public Phase<EntitySystem> EndPhase { get; }

    public StandardRootPhase(World world)
    {
        World = world;

        StartPhase = new(world);
        UpdatePhase = new(world);
        DrawPhase = new(world);
        EndPhase = new(world);

        StartPhase.Add(new ScreenClearInitSystem());

        UpdatePhase.Add(new InputSystem());
        UpdatePhase.Add(new DisplayToWorldSystem());

        DrawPhase.PreDrawPhase.Add(new ScreenClearSystem());

        DrawPhase.PreDrawPhase.Add(new PreserveAspectRatioSystem());
        DrawPhase.PreDrawPhase.Add(new WindowSizedResolutionSystem());

        DrawPhase.Add(new SpriteDrawSystem());
        DrawPhase.Add(new TextDrawSystem());

        DrawPhase.PostDrawPhase.Add(new SwapBuffersToWindowSystem());
    }

    /// <summary>
    /// Executes the start phase.
    /// </summary>
    public void Start()
    {
        StartPhase.Execute();
    }

    /// <summary>
    /// Executes the update phase.
    /// </summary>
    public void Update()
    {
        UpdatePhase.Execute();
    }

    /// <summary>
    /// Executes the draw phase.
    /// </summary>
    public void Draw()
    { 
        DrawPhase.Execute();
    }

    /// <summary>
    /// Executes the end phase.
    /// </summary>
    public void End()
    {
        EndPhase.Execute();
    }
}