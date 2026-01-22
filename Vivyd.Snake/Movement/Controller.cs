using Vivyd.ECS.Systems;
using Vivyd.ECS;
using Vivyd.Inputs.Keyboards;

namespace Vivyd.Snake;

public record DirectionalController(int MaxBufferedInputs = 1) : Component
{
    readonly Queue<Direction> selectedDirections = new();
    public int MaxBufferedInputs = MaxBufferedInputs;

    public Direction? Get()
    {
        if (selectedDirections.Count == 0) return null;
        return selectedDirections.Dequeue();
    }

    public void Add(Direction direction)
    {
        if (selectedDirections.Count == MaxBufferedInputs)
            selectedDirections.Dequeue();

        selectedDirections.Enqueue(direction);
    }
}

public class DirectionControllerSystem : EntitySystem
{
    readonly With<DirectionalController> controller = new();

    readonly Dictionary<Direction, (Key, Key)> directionsToKeys = new()
        {
            { Direction.Up, (Key.W, Key.Up) },
            { Direction.Down, (Key.S, Key.Down) },
            { Direction.Left, (Key.A, Key.Left) },
            { Direction.Right, (Key.D, Key.Right) }
        };

    public override void Execute()
    {
        foreach (var e in GetEntities(controller))
        {
            var controller = e.Get(this.controller);
            var keyboard = Services.Get<IKeyboard>();

            foreach (var (d, (key1, key2)) in directionsToKeys)
            {
                if (keyboard.IsPressed(key1) || keyboard.IsPressed(key2))
                {
                    controller.Add(d);
                    return;
                }
            }
        }
    }
}