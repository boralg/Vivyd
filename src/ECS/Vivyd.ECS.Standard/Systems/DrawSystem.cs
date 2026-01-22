using Vivyd.Rendering;

namespace Vivyd.ECS.Standard.Systems;

/// <summary>
/// Abstract base class for systems that draw entities.
/// </summary>
public abstract class DrawSystem : ECS.Systems.EntitySystem
{
    /// <summary>
    /// The list of active renderers that take part of this system's drawing operations.
    /// </summary>
    public abstract List<IRenderer> ActiveRenderers { get; }
    public sealed override void Execute()
    {
        throw new NotImplementedException();
    }

    public abstract void Execute(EntityCollection entities);
}