using Vivyd.Rendering;

namespace Vivyd.ECS.Standard;

/// <summary>
/// Represents an abstract base record for material components.
/// </summary>
public abstract record MaterialComponent : Component;

/// <summary>
/// Represents a material component for <see cref="Sprite"/>s.
/// </summary>
public record SpriteMaterialComponent(ISpriteMaterial Material) : MaterialComponent
{
    /// <summary>
    /// The material of the entity's <see cref="Sprite"/>.
    /// </summary>
    public ISpriteMaterial Material = Material;
}

/// <summary>
/// Represents a material component for entities that have a <see cref="MeshComponent"/>.
/// </summary>
public record MeshMaterialComponent(IMeshMaterial Material) : MaterialComponent
{
    /// <summary>
    /// The material of the entity'a <see cref="MeshComponent"/>.
    /// </summary>
    public IMeshMaterial Material = Material;
}