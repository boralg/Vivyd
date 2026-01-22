using SharpDX.DirectInput;
using Vivyd.Inputs.DirectX;
using Vivyd.Windowing;

namespace Vivyd.Inputs.Mice.DirectX;

public class RawMouseDirectX : IRawMouse, IBufferedInput
{
    Mouse mouse;

    public event Action<Button, bool>? ButtonChanged;
    public event Action<Int2>? Moved;
    public event Action<int>? Scrolled;

    IWindow window;

    public RawMouseDirectX(InputDirectX input)
    {
        window = input.Window;
        mouse = new(input.DirectInput);

        mouse.Properties.AxisMode = DeviceAxisMode.Relative;
        mouse.Properties.BufferSize = 128;
        mouse.Acquire();
    }

    public void Update()
    {
        mouse.Poll();
        var data = mouse.GetBufferedData();

        // stop emitting input when window is not active (to conform with silk/sdl2 behavior)
        if (!window.IsActive) return;

        Int2 movement = Int2.Zero;
        int scroll = 0;

        foreach (var state in data)
        {
            if (state.IsButton)
            {
                Button button = state.Offset switch
                {
                    MouseOffset.Buttons0 => Button.Left,
                    MouseOffset.Buttons1 => Button.Right,
                    MouseOffset.Buttons2 => Button.Middle,
                    _ => Button.Unknown
                };

                ButtonChanged?.Invoke(button, state.Value != 0);
                continue;
            }

            switch (state.Offset)
            {
                case MouseOffset.X:
                    movement.X += state.Value;
                    break;
                case MouseOffset.Y:
                    movement.Y += state.Value;
                    break;
                case MouseOffset.Z:
                    scroll += state.Value;
                    break;
            }
        }

        // TODO: if the mouse moves and returns to its starting position during a single frame,
        // TODO: the movement is not registered (not sure if this is to be worried about)
        if (movement != Int2.Zero) Moved?.Invoke(movement);
        if (scroll != 0) Scrolled?.Invoke(scroll);
    }
}