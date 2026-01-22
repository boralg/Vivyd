using Vivyd.ECS.Standard;

namespace Vivyd.ECS.Scenes;

/// <summary>
/// Represents the base class for scenes in the application.
/// </summary>
public abstract class Scene
{
    /// <summary>
    /// Initializes the scene with the specified root phase.
    /// </summary>
    public abstract void Initialize(StandardRootPhase RootPhase);
}