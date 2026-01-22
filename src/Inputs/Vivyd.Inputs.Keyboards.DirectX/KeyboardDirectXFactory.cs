using Vivyd.Inputs.DirectX;

namespace Vivyd.Inputs.Keyboards.DirectX;

public static class KeyboardDirectXFactory
{
    public static RawKeyboardDirectX CreateRawKeyboard(this InputDirectX input) => new(input);
    public static Keyboard<RawKeyboardDirectX> CreateKeyboard(this InputDirectX input) => new(new(input));
}