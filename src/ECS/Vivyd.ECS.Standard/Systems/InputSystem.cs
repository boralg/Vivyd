using Vivyd.ECS.Systems;
using Vivyd.Inputs;

namespace Vivyd.ECS.Standard.Systems;

/// <summary>
/// System responsible for updating the input service.
/// </summary>
public class InputSystem : EntitySystem
{
    public override void Execute()
    {
        Services.Get<IInput>().Update();
    }
}