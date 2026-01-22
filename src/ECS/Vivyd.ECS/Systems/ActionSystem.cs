namespace Vivyd.ECS.Systems;

/// <summary>
/// Represents an EntitySystem that executes a specific action.
/// </summary>
public class ActionSystem : EntitySystem
{
    Action executeAction;

    /// <summary>
    /// Creates a new ActionSystem with the specified action.
    /// </summary>
    public ActionSystem(Action executeAction)
    {
        this.executeAction = executeAction;
    }

    /// <summary>
    /// Executes the action associated with the ActionSystem.
    /// </summary>
    public override void Execute()
    {
        executeAction();
    }
}