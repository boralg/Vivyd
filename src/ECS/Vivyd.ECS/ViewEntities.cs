using System.Numerics;

namespace Vivyd.ECS;

/// <summary>
/// Builder for <see cref="View"/>s.
/// </summary>
public class ViewEntities
{
    BigInteger requiredComponentFlags, excludedComponentFlags;
    bool excludeAllOtherComponents;

    BigInteger requiredTagFlags, excludedTagFlags;
    bool excludeAllOtherTags;

    /// <summary>
    /// Create a View builder with an empty View, open for extension.
    /// </summary>
    public ViewEntities()
    {
        requiredComponentFlags = 0;
        excludedComponentFlags = 0;
        excludeAllOtherComponents = false;

        requiredTagFlags = 0;
        excludedTagFlags = 0;
        excludeAllOtherTags = false;
    }

    /// <summary>
    /// Create the built <see cref="View"/>.
    /// </summary>
    /// <returns>The <see cref="View"/>.</returns>
    public View Create() => new(requiredComponentFlags, excludedComponentFlags, excludeAllOtherComponents,
        requiredTagFlags, excludedTagFlags, excludeAllOtherTags);

    /// <summary>
    /// Accept all entities.
    /// </summary>
    public static ViewEntities All => new();

    /// <summary>
    /// Accept no entities.
    /// </summary>
    public static ViewEntities None => new ViewEntities().Only();

    /// <summary>
    /// Accept all entities which have a <see cref="Component"/> of type <typeparamref name="T"/>.
    /// </summary>
    public ViewEntities With<T>() where T : Component
    {
        requiredComponentFlags |= TypeToBit<T>();
        return this;
    }

    /// <summary>
    /// Accept all entities which have <see cref="Component"/>s of types <typeparamref name="T1"/> and
    /// <typeparamref name="T2"/>.
    /// </summary>
    public ViewEntities With<T1, T2>() where T1 : Component where T2 : Component
    {
        requiredComponentFlags |= TypeToBit<T1>() | TypeToBit<T2>();
        return this;
    }

    /// <summary>
    /// Accept all entities which have <see cref="Component"/>s of types <typeparamref name="T1"/>,
    /// <typeparamref name="T2"/>, and <typeparamref name="T3"/>.
    /// </summary>
    public ViewEntities With<T1, T2, T3>() where T1 : Component where T2 : Component where T3 : Component
    {
        requiredComponentFlags |= TypeToBit<T1>() | TypeToBit<T2>() | TypeToBit<T3>();
        return this;
    }

    /// <summary>
    /// Accept all entities which have <see cref="Component"/>s of types <typeparamref name="T1"/>,
    /// <typeparamref name="T2"/>, <typeparamref name="T3"/>, and <typeparamref name="T4"/>.
    /// </summary>
    public ViewEntities With<T1, T2, T3, T4>() where T1 : Component where T2 : Component where T3 : Component where T4 : Component
    {
        requiredComponentFlags |= TypeToBit<T1>() | TypeToBit<T2>() | TypeToBit<T3>() | TypeToBit<T4>();
        return this;
    }

    /// <summary>
    /// Accept all entities which have <see cref="Component"/>s of types <typeparamref name="T1"/>,
    /// <typeparamref name="T2"/>, <typeparamref name="T3"/>, <typeparamref name="T4"/>, and <typeparamref name="T5"/>.
    /// </summary>
    public ViewEntities With<T1, T2, T3, T4, T5>() where T1 : Component where T2 : Component where T3 : Component where T4 : Component where T5 : Component
    {
        requiredComponentFlags |= TypeToBit<T1>() | TypeToBit<T2>() | TypeToBit<T3>() | TypeToBit<T4>() | TypeToBit<T5>();
        return this;
    }


    /// <summary>
    /// Accept all entities which do not have a <see cref="Component"/> of type <typeparamref name="T"/>.
    /// </summary>
    public ViewEntities Except<T>() where T : Component
    {
        excludedComponentFlags |= TypeToBit<T>();
        return this;
    }

    /// <summary>
    /// Accept all entities which do not have <see cref="Component"/>s of types <typeparamref name="T1"/> and
    /// <typeparamref name="T2"/>.
    /// </summary>
    public ViewEntities Except<T1, T2>() where T1 : Component where T2 : Component
    {
        excludedComponentFlags |= TypeToBit<T1>() | TypeToBit<T2>();
        return this;
    }

    /// <summary>
    /// Accept all entities which do not have <see cref="Component"/>s of types <typeparamref name="T1"/>,
    /// <typeparamref name="T2"/>, and <typeparamref name="T3"/>.
    /// </summary>
    public ViewEntities Except<T1, T2, T3>() where T1 : Component where T2 : Component where T3 : Component
    {
        excludedComponentFlags |= TypeToBit<T1>() | TypeToBit<T2>() | TypeToBit<T3>();
        return this;
    }

    /// <summary>
    /// Accept all entities which do not have <see cref="Component"/>s of types <typeparamref name="T1"/>,
    /// <typeparamref name="T2"/>, <typeparamref name="T3"/>, and <typeparamref name="T4"/>.
    /// </summary>
    public ViewEntities Except<T1, T2, T3, T4>() where T1 : Component where T2 : Component where T3 : Component where T4 : Component
    {
        excludedComponentFlags |= TypeToBit<T1>() | TypeToBit<T2>() | TypeToBit<T3>() | TypeToBit<T4>();
        return this;
    }

    /// <summary>
    /// Accept all entities which do not have <see cref="Component"/>s of types <typeparamref name="T1"/>,
    /// <typeparamref name="T2"/>, <typeparamref name="T3"/>, <typeparamref name="T4"/>, and <typeparamref name="T5"/>.
    /// </summary>
    public ViewEntities Except<T1, T2, T3, T4, T5>() where T1 : Component where T2 : Component where T3 : Component where T4 : Component where T5 : Component
    {
        excludedComponentFlags |= TypeToBit<T1>() | TypeToBit<T2>() | TypeToBit<T3>() | TypeToBit<T4>() | TypeToBit<T5>();
        return this;
    }

    /// <summary>
    /// Accept all entities which have only the specified <see cref="Component"/>s.
    /// </summary>
    public ViewEntities Only()
    {
        excludeAllOtherComponents = true;
        return this;
    }

    /// <summary>
    /// Accept all entities which have the specified Tags.
    /// </summary>
    public ViewEntities TaggedWith(params string[] tags)
    {
        foreach (var tag in tags)
            requiredTagFlags |= Tags.GetBit(tag);

        return this;
    }

    /// <summary>
    /// Accept all entities which have only the specified Tags.
    /// </summary>
    public ViewEntities TaggedOnlyWith(params string[] tags)
    {
        excludeAllOtherTags = true;
        return TaggedWith(tags);
    }

    /// <summary>
    /// Accept all entities which do not have the specified Tags.
    /// </summary>
    public ViewEntities NotTaggedWith(params string[] tags)
    {
        foreach (var tag in tags)
            excludedTagFlags |= Tags.GetBit(tag);

        return this;
    }

    internal static BigInteger TypeToBit<T>() where T : Component => ComponentType<T>.Instance.Bit;
}