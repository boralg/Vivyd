using System.Drawing;

namespace Vivyd;

public static class Int2Extensions
{
    public static Int2 ToInt2(this Point point) => new(point.X, point.Y);
    public static Point ToPoint(this Int2 int2) => new(int2.X, int2.Y);
}