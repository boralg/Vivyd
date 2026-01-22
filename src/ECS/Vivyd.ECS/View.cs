using System.Numerics;

namespace Vivyd.ECS;

/// <summary>
/// Represents a view for filtering entities based on their components and tags.
/// </summary>
public record View
{
    readonly BigInteger requiredComponentFlags, excludedComponentFlags;
    readonly bool excludeAllOtherComponents;

    readonly BigInteger requiredTagFlags, excludedTagFlags;
    readonly bool excludeAllOtherTags;

    /// <summary>
    /// Initializes a new View with the specified component and tag flags.
    /// </summary>
    internal View(BigInteger requiredComponentFlags, BigInteger excludedComponentFlags, bool excludeAllOtherComponents,
        BigInteger requiredTagFlags, BigInteger excludedTagFlags, bool excludeAllOtherTags)
    {
        this.requiredComponentFlags = requiredComponentFlags;
        this.excludedComponentFlags = excludedComponentFlags;
        this.excludeAllOtherComponents = excludeAllOtherComponents;

        this.requiredTagFlags = requiredTagFlags;
        this.excludedTagFlags = excludedTagFlags;
        this.excludeAllOtherTags = excludeAllOtherTags;
    }

    /// <summary>
    /// Determines whether the specified entity slot is contained by this view.
    /// </summary>
    internal bool Contains(EntitySlot entity) => entity.IsContainedBy(this);

    /// <summary>
    /// Determines whether the specified type flags satisfy the component requirements of this view.
    /// </summary>
    internal bool ContainsComponents(BigInteger typeFlags) => excludeAllOtherComponents ?
        typeFlags == requiredComponentFlags :
        (typeFlags & requiredComponentFlags) == requiredComponentFlags && (typeFlags & excludedComponentFlags) == 0;

    /// <summary>
    /// Determines whether the specified tag flags satisfy the tag requirements of this view.
    /// </summary>
    internal bool ContainsTags(BigInteger tagFlags) => excludeAllOtherTags ?
        tagFlags == requiredTagFlags :
        (tagFlags & requiredTagFlags) == requiredTagFlags && (tagFlags & excludedTagFlags) == 0;
}