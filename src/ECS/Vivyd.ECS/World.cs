namespace Vivyd.ECS;

public class World
{
    public IApp App { get; }

    Bag<EntitySlot> entities;
    InfiniteArray<InfiniteArray<Component>?> typeComponents;
    InfiniteArray<InfiniteArray<ComponentTypeInstance>?> activeTypes;
    Dictionary<View, Bag<Entity>> queryStores;

    Bag<long> destroyedEntityIds;

    public int Id { get; }
    long NextEntityId { get; set; }

    public World(IApp app)
    {
        App = app;

        entities = new();
        typeComponents = new();
        activeTypes = new();
        queryStores = new();

        destroyedEntityIds = new();
    }

    internal bool IsEntityAlive(long id) => id == entities[EntityId.ToIndex(id)].Id;
    internal bool IsEntityContainedBy(long id, View view) => view.Contains(entities[EntityId.ToIndex(id)]);

    internal Entity SpawnNewEntity()
    {
        if (destroyedEntityIds.Count > 0)
        {
            var index = EntityId.ToIndex(destroyedEntityIds.RemoveLast());
            entities[index].Reinitialize();

            return new(entities[index].Id, this);
        }

        EntitySlot newEntity = new(NextEntityId++, this);
        entities.Add(newEntity);

        return new(newEntity.Id, this);
    }

    public EntityCollection GetEntities(View view)
    {
        if (!queryStores.TryGetValue(view, out var queryStore))
        {
            queryStore = new();
            queryStores.Add(view, queryStore);
        }

        queryStore.Clear();

        foreach (var entity in entities)
            if (entity.IsAlive() && view.Contains(entity))
                queryStore.Add(new(entity.Id, this));

        return new(queryStore);
    }

    internal void DestroyEntity(long id)
    {
        var index = EntityId.ToIndex(id);

        entities[index].SetDestroyed();
        destroyedEntityIds.Add(id);
    }

    //TODO: add component ids
    internal void AddComponent<T>(long id, T component) where T : Component
    {
        var index = EntityId.ToIndex(id);

        var type = ComponentType<T>.Instance;
        var rootType = type.RootType;

        UnregisterComponentHierarchy(index, rootType);

        activeTypes[rootType.Id] ??= new();
        activeTypes[rootType.Id]![index] = type;

        while (type is not null)
        {
            typeComponents[type.Id] ??= new();
            typeComponents[type.Id]![index] = component;
            entities[index].RegisterComponent(type.Bit);

            type = type.BaseType;
        }
    }
    internal void RemoveComponent<T>(long id) where T : Component
    {
        var index = EntityId.ToIndex(id);
        if (!entities[index].HasComponent<T>()) return;

        UnregisterComponentHierarchy(index, ComponentType<T>.Instance.RootType);
    }

    void UnregisterComponentHierarchy(int index, ComponentTypeInstance rootType)
    {
        var activeType = activeTypes[rootType.Id]?[index];

        while (activeType is not null)
        {
            entities[index].UnregisterComponent(activeType.Bit);
            activeType = activeType.BaseType;
        }
    }

    internal T? GetComponent<T>(long id) where T : Component
    {
        var index = EntityId.ToIndex(id);
        var typeId = ComponentType<T>.Instance.Id;

        if (entities[index].HasComponent<T>())
            return (T)typeComponents[typeId]![index];
        return default;
    }
    internal T GivenComponent<T>(long id) where T : Component
    {
        var index = EntityId.ToIndex(id);
        var typeId = ComponentType<T>.Instance.Id;

        return (T)typeComponents[typeId]![index];
    }

    internal bool HasComponent<T>(long id) where T : Component
    {
        return entities[EntityId.ToIndex(id)].HasComponent<T>();
    }

    internal void AddTag(long id, string tag)
    {
        var index = EntityId.ToIndex(id);
        entities[index].AddTag(tag);
    }
    internal void RemoveTag(long id, string tag)
    {
        var index = EntityId.ToIndex(id);
        entities[index].RemoveTag(tag);
    }
    internal bool HasTag(long id, string tag)
    {
        var index = EntityId.ToIndex(id);
        return entities[index].HasTag(tag);
    }

    internal Bag<string> GetTags(long id)
    {
        var index = EntityId.ToIndex(id);
        return entities[index].AllTags;
    }

    internal void Unload()
    {
        entities.Clear();
        destroyedEntityIds.Clear();
    }
}