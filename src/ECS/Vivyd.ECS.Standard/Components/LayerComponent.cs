using Vivyd.Rendering;

namespace Vivyd.ECS.Standard;

/// <summary>
/// Represents a layer component to customize the draw order of drawable entities.
/// </summary>
public record LayerComponent(ILayer Layer) : Component
{
    /// <summary>
    /// The layer the entity is assigned to.
    /// </summary>
    public ILayer Layer = Layer;
}