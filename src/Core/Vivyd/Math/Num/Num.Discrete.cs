using System.Numerics;

namespace Vivyd;

public static partial class Num
{
    public static T Abs<T>(T value) where T : INumber<T> => value > T.AdditiveIdentity ? value : -value;

    public static int Floor(float value) => (int)MathF.Floor(value);

    public static int Ceiling(float value) => (int)MathF.Ceiling(value);

    public static T Max<T>(T value1, T value2) where T : IComparisonOperators<T, T>
        => value1 > value2 ? value1 : value2;

    public static T Min<T>(T value1, T value2) where T : IComparisonOperators<T, T>
        => value1 < value2 ? value1 : value2;

    public static T Clamp<T>(T value, T min, T max) where T : IComparisonOperators<T, T>
        => Min(Max(value, min), max);

    public static int Sign<T>(T value) where T : INumber<T>
    {
        if (value < T.AdditiveIdentity) return -1;
        if (value > T.AdditiveIdentity) return 1;
        return 0;
    }
}