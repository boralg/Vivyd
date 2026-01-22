namespace Vivyd.ECS.Systems;

/// <summary>
/// Represents the base class for all entity systems. Entity systems provide the behavior for a specific set of entities.
/// </summary>
public abstract class EntitySystem
{
    /// <summary>
    /// The World this system is registered in.
    /// </summary>
    public World? World { get; private set; }

    /// <summary>
    /// The application the World is created in.
    /// </summary>
    protected IApp App => World!.App;

    /// <summary>
    /// The services of the application.
    /// </summary>
    protected IServiceStore Services => App.Services;

    /// <summary>
    /// Initializes the EntitySystem in the specified World.
    /// </summary>
    internal void Initialize(World world)
    {
        World = world;
        OnInitialize();
    }

    /// <summary>
    /// Called when the EntitySystem is initialized.
    /// </summary>
    protected virtual void OnInitialize()
    { }

    /// <summary>
    /// Executes the EntitySystem's main logic.
    /// </summary>
    public abstract void Execute();

    /// <summary>
    /// Spawns a new Entity in the World.
    /// </summary>
    protected Entity SpawnNew() => World!.SpawnNewEntity();

    /// <summary>
    /// Gets the entities in the World that match the specified View.
    /// </summary>
    protected EntityCollection GetEntities(View view) => World!.GetEntities(view);
}