using Vivyd.ECS.Systems;
using Vivyd.ECS;
using Vivyd.Inputs.Keyboards;
using Vivyd.ECS.Standard;

namespace Vivyd.Spaceship;

public record HorizontalTilt(float Amount, float Speed, float MaxAmount, float Decay) : Component
{
    public float Amount = Amount;
    public float Speed = Speed;
    public float MaxAmount = MaxAmount;
    public float Decay = Decay;
}

public class KeyboardTiltSystem : EntitySystem
{
    With<Transform, HorizontalTilt> tilt = new();

    public override void Execute()
    {
        foreach (var e in GetEntities(this.tilt))
        {
            var (transform, tilt) = e.Get(this.tilt);
            var keyboard = Services.Get<IKeyboard>();

            if (keyboard.IsDown(Key.A))
            {
                AddTilt(tilt, tilt.Speed * Services.Get<Time>().DeltaTime);
            }
            else if (keyboard.IsDown(Key.D))
            {
                AddTilt(tilt, -tilt.Speed * Services.Get<Time>().DeltaTime);
            }
            else
            {
                tilt.Amount *= tilt.Decay;
            }

            transform.Rotation = tilt.Amount;
        }
    }

    void AddTilt(HorizontalTilt tilt, float amount)
    {
        if (MathF.Sign(tilt.Amount) == MathF.Sign(amount))
        {
            tilt.Amount += amount;
        }
        else
        {
            tilt.Amount += 8 * amount;
        }

        tilt.Amount = float.Clamp(tilt.Amount, -tilt.MaxAmount, tilt.MaxAmount);
    }
}
