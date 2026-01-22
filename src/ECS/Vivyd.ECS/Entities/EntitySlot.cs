using System.Numerics;

namespace Vivyd.ECS;

internal class EntitySlot
{
    public long Id { get; private set; }
    BigInteger componentFlags;
    BigInteger tagFlags;

    public EntitySlot(long id, World world)
    {
        Id = EntityId.SetWorld(id, world.Id);
        componentFlags = 0;
        tagFlags = 0;
    }

    internal bool IsContainedBy(View view) => view.ContainsComponents(componentFlags) && view.ContainsTags(tagFlags);

    internal bool IsAlive() => EntityId.IsAlive(Id);

    internal bool HasComponent<T>() where T : Component => (componentFlags & ComponentType<T>.Instance.Bit) != 0;
    internal bool HasComponent(BigInteger componentBit) => (componentFlags & componentBit) != 0;

    internal bool HasTag(string tag) => (tagFlags & Tags.GetBit(tag)) != 0;

    internal void SetDestroyed()
    {
        Id = EntityId.UnsetAlive(Id);
        componentFlags = 0;
        tagFlags = 0;
    }

    internal void Reinitialize()
    {
        Id = EntityId.RefreshGeneration(EntityId.SetAlive(Id));
    }

    internal void RegisterComponent<T>() where T : Component
    {
        componentFlags |= ComponentType<T>.Instance.Bit;
    }
    internal void RegisterComponent(BigInteger componentBit)
    {
        componentFlags |= componentBit;
    }
    internal void UnregisterComponent<T>() where T : Component
    {
        if (HasComponent<T>())
            componentFlags ^= ComponentType<T>.Instance.Bit;
    }
    internal void UnregisterComponent(BigInteger componentBit)
    {
        if (HasComponent(componentBit))
            componentFlags ^= componentBit;
    }

    internal void AddTag(string tag)
    {
        tagFlags |= Tags.GetBit(tag);
    }
    internal void RemoveTag(string tag)
    {
        if (HasTag(tag))
            tagFlags ^= Tags.GetBit(tag);
    }

    internal Bag<string> AllTags => Tags.GetTags(tagFlags);
}