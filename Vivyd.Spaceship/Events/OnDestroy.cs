using Vivyd.ECS.Systems;
using Vivyd.ECS;

namespace Vivyd.Spaceship;


public abstract class OnDestroySystem : EntitySystem
{
    public override void Execute()
    {
        throw new NotImplementedException();
    }

    public abstract void Execute(Entity entity);
}
