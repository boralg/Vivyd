using Vivyd.ECS.Systems;

namespace Vivyd.ECS.Standard.Systems;

/// <summary>
/// System responsible creating a default black clear color for the camera displays.
/// </summary>
public class ScreenClearInitSystem : EntitySystem
{
    public override void Execute()
    {
        SpawnNew().Add(new ClearColor(Color.Black));
    }
}