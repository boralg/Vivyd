using SharpDX.DirectInput;
using Vivyd.Windowing;

namespace Vivyd.Inputs.DirectX;

public class InputDirectX : IInput
{
    public DirectInput DirectInput { get; }
    public IWindow Window { get; }

    Input input;

    public InputDirectX(IWindow window)
    {
        DirectInput = new();
        Window = window;

        input = new();
    }

    public IInput Add(IBufferedInput bufferedInput) => input.Add(bufferedInput);
    public void Update() => input.Update();
}