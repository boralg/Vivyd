using Vivyd.ECS;
using Vivyd.ECS.Standard;
using Vivyd.ECS.Systems;
using Vivyd.Inputs.Keyboards;

namespace Vivyd.Spaceship;

public record KeyboardController : Component;

public class KeyboardControllerSystem : EntitySystem
{
    With<Transform, Movement, KeyboardController> controller = new();

    public override void Execute()
    {
        foreach (var e in GetEntities(controller))
        {
            var move = Vector2.Zero;
            var keyboard = Services.Get<IKeyboard>();

            if (keyboard.IsDown(Key.W))
            {
                move.Y += 1f;
            }
            if (keyboard.IsDown(Key.S))
            {
                move.Y -= 1f;
            }
            if (keyboard.IsDown(Key.A))
            {
                move.X -= 1f;
            }
            if (keyboard.IsDown(Key.D))
            {
                move.X += 1f;
            }
            
            e.Get<Transform>().Position += move * e.Get<Movement>().Speed * Services.Get<Time>().DeltaTime;
        }
    }
}