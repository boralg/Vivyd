namespace Vivyd.ECS;

/// <summary>
/// Represents an entity within a World. An entity is a basic unit that may have components and tags attached to it.
/// </summary>
public readonly partial struct Entity
{
    /// <summary>
    /// The unique identifier (within the current world) of the entity.
    /// </summary>
    public long Id { get; }

    /// <summary>
    /// The world to which the entity belongs.
    /// </summary>
    internal readonly World world;

    /// <summary>
    /// Initializes a new Entity.
    /// </summary>
    /// <param name="id">The unique identifier for the entity.</param>
    /// <param name="world">The world to which the entity belongs.</param>
    internal Entity(long id, World world)
    {
        Id = id;
        this.world = world;
    }

    /// <summary>
    /// Determines whether the entity is alive.
    /// </summary>
    /// <returns>True if the entity is alive, false otherwise.</returns>
    public bool IsAlive() => world.IsEntityAlive(Id);

    /// <summary>
    /// Determines whether the entity is contained within a specified view.
    /// </summary>
    /// <param name="view">The view to check for entity containment.</param>
    /// <returns>True if the entity is contained within the view, false otherwise.</returns>
    public bool IsIn(View view) => world.IsEntityContainedBy(Id, view);

    /// <summary>
    /// Determines whether the entity has a specified type of component attached.
    /// </summary>
    /// <typeparam name="T">The component type to check for.</typeparam>
    /// <returns>True if the entity has the specified component type, false otherwise.</returns>
    public bool Has<T>() where T : Component => IsAlive() && world.HasComponent<T>(Id);

    /// <summary>
    /// Gets the component with the specific type attached to the entity.
    /// </summary>
    /// <typeparam name="T">The type of the component to retrieve.</typeparam>
    /// <returns>The component of the specified type, or null if the entity does not have the component.</returns>
    public T? Query<T>() where T : Component
    {
        if (!IsAlive()) return default;
        return world.GetComponent<T>(Id);
    }

    /// <summary>
    /// Gets the component of a With-view attached to the entity.
    /// </summary>
    /// <typeparam name="T">The type of the component to retrieve.</typeparam>
    /// <returns>The component of the specified type, or null if the entity does not have the component.</returns>
    public T? Query<T>(With<T> bundle) where T : Component
    {
        if (!IsAlive()) return default;
        return world.GetComponent<T>(Id);
    }

    /// <summary>
    /// Gets the component with the specific type attached to the entity, assuming that the component exists.
    /// </summary>
    /// <typeparam name="T">The component type to retrieve.</typeparam>
    /// <returns>The component of the specified type.</returns>
    public T Get<T>() where T : Component => world.GivenComponent<T>(Id);

    /// <summary>
    /// Gets the component of a With-view attached to the entity, assuming that the component exists.
    /// </summary>
    /// <typeparam name="T">The component type to retrieve.</typeparam>
    /// <returns>The component of the specified type.</returns>
    public T Get<T>(With<T> with) where T : Component => world.GivenComponent<T>(Id);

    /// <summary>
    /// Adds a component of the specified type to the entity.
    /// </summary>
    /// <typeparam name="T">The component type to add.</typeparam>
    /// <param name="component">The component instance to add to the entity.</param>
    /// <returns>The modified entity.</returns>
    public Entity Add<T>(T component) where T : Component
    {
        if (!IsAlive()) return this;

        world.AddComponent(Id, component);
        return this;
    }

    /// <summary>
    /// Removes a component of the specified type from the entity.
    /// </summary>
    /// <typeparam name="T">The component type to remove.</typeparam>
    /// <returns>The modified entity.</returns>
    public Entity Remove<T>() where T : Component
    {
        if (!IsAlive()) return this;

        world.RemoveComponent<T>(Id);
        return this;
    }

    /// <summary>
    /// Adds a tag to the entity.
    /// </summary>
    /// <param name="tag">The tag to add to the entity.</param>
    /// <returns>The modified entity.</returns>
    public Entity AddTag(string tag)
    {
        if (!IsAlive()) return this;

        world.AddTag(Id, tag);
        return this;
    }

    /// <summary>
    /// Removes a tag from the entity.
    /// </summary>
    /// <param name="tag">The tag to remove from the entity.</param>
    /// <returns>The modified entity.</returns>
    public Entity RemoveTag(string tag)
    {
        if (!IsAlive()) return this;

        world.RemoveTag(Id, tag);
        return this;
    }

    /// <summary>
    /// Determines whether the entity has a specified tag.
    /// </summary>
    /// <param name="tag">The tag to check for.</param>
    /// <returns>True if the entity has the specified tag, false otherwise.</returns>
    public bool HasTag(string tag) => IsAlive() && world.HasTag(Id, tag);

    /// <summary>
    /// Gets the tags associated with the entity.
    /// </summary>
    /// <value>The collection of tags associated with the entity.</value>
    public Bag<string> Tags
    {
        get
        {
            if (!IsAlive()) return ECS.Tags.GetTags(0);
            return world.GetTags(Id);
        }
    }

    /// <summary>
    /// Destroys the entity, removing it from the world.
    /// </summary>
    public void Destroy()
    {
        if (!IsAlive()) return;
        world.DestroyEntity(Id);
    }
}