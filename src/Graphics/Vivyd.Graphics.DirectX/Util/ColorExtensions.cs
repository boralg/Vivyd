using SharpDX.Mathematics.Interop;

namespace Vivyd.Graphics.DirectX.Util;

public static class ColorExtensions
{
    public static RawColor4 ToRawColor(this Color color)
    {
        var c = color.ToColor4();
        return new(c.R, c.G, c.B, c.A);
    }
}