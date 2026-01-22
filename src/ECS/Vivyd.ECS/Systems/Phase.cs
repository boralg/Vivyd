namespace Vivyd.ECS.Systems;

/// <summary>
/// Represents a phase of the game logic, expressed as an EntitySystem that executes other EntitySystems.
/// </summary>
public class Phase<T> : EntitySystem where T : EntitySystem
{
    /// <summary>
    /// Gets the list of systems in the phase.
    /// </summary>
    protected List<T> Systems { get; }

    /// <summary>
    /// Creates a new Phase in the specified World.
    /// </summary>
    public Phase(World world) : this()
    {
        Initialize(world);
    }

    public Phase()
    {
        Systems = new();
    }

    /// <summary>
    /// Adds a system to the phase.
    /// </summary>
    public Phase<T> Add(T system)
    {
       Systems.Add(system);

        if (World is not null)
            system.Initialize(World);

        return this;
    }

    protected override void OnInitialize()
    {
        foreach (var system in Systems)
            system.Initialize(World!);

        base.OnInitialize();
    }

    /// <summary>
    /// Executes all systems in the phase.
    /// </summary>
    public override void Execute()
    {
        foreach (var system in Systems)
            system.Execute();
    }
}