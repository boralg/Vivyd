using Vivyd.Inputs.DirectX;

namespace Vivyd.Inputs.Mice.DirectX;

public static class MouseDirectXFactory
{
    public static RawMouseDirectX CreateRawMouse(this InputDirectX input) => new(input);
    public static Mouse<RawMouseDirectX> CreateMouse(this InputDirectX input) => new(new(input), input.Window);

    public static RawCursorWinForms CreateRawCursor(this InputDirectX input) => new(input.Window);
    public static Cursor<RawCursorWinForms> CreateCursor(this InputDirectX input) => new(new(input.Window), input.Window);
}