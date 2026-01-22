using System.Numerics;

namespace Vivyd;

public static partial class Num
{
    public static T Distance<T>(T value1, T value2) where T : INumber<T> => Abs(value1 - value2);

    public static TValue Lerp<TValue, TAmount>(TValue value1, TValue value2, TAmount amount)
        where TValue : IAdditionOperators<TValue, TValue, TValue>, ISubtractionOperators<TValue, TValue, TValue>,
        IMultiplyOperators<TValue, TAmount, TValue>
        where TAmount : INumber<TAmount>
        => value1 + (value2 - value1) * amount;
    public static float Lerp(float value1, float value2, float amount) => Lerp<float, float>(value1, value2, amount);

    public static TValue LerpPrecise<TValue, TAmount>(TValue value1, TValue value2, TAmount amount)
        where TValue : IAdditionOperators<TValue, TValue, TValue>, IMultiplyOperators<TValue, TAmount, TValue>
        where TAmount : INumber<TAmount>
        => value1 * (TAmount.MultiplicativeIdentity - amount) + value2 * amount;
    public static float LerpPrecise(float value1, float value2, float amount) => LerpPrecise<float, float>(value1, value2, amount);

    public static TValue Map<TValue, TAmount>(TAmount x, TAmount x1, TValue y1, TAmount x2, TValue y2)
        where TValue : IAdditionOperators<TValue, TValue, TValue>, ISubtractionOperators<TValue, TValue, TValue>,
        IMultiplyOperators<TValue, TAmount, TValue>
        where TAmount : INumber<TAmount>
        => Lerp(y1, y2, (x - x1) / (x2 - x1));
    public static float Map(float x, float x1, float y1, float x2, float y2) => Map<float, float>(x, x1, y1, x2, y2);

    /// <summary>
    /// Converts radians to degrees.
    /// </summary>
    /// <param name="radians">The value to convert.</param>
    /// <returns>The converted value.</returns>
    public static float ToDegrees(float radians) => radians * 57.295779513082320876798154814105f;

    /// <summary>
    /// Converts degrees to radians.
    /// </summary>
    /// <param name="degrees">The value to convert.</param>
    /// <returns>The converted value.</returns>
    public static float ToRadians(float degrees) => degrees * 0.017453292519943295769236907684886f;

    public static float WrapAngle(float angle)
    {
        if (angle is > -Pi and <= Pi)
            return angle;

        angle %= TwoPi;
        return angle switch
        {
            <= -Pi => angle + TwoPi,
            > Pi => angle - TwoPi,
            _ => angle
        };
    }

    public static TValue Hermite<TValue, TAmount>(TValue value1, TValue tangent1, TValue value2, TValue tangent2, TAmount amount)
        where TValue : IAdditionOperators<TValue, TValue, TValue>, ISubtractionOperators<TValue, TValue, TValue>,
        IMultiplyOperators<TValue, TAmount, TValue>
        where TAmount : INumber<TAmount>
    {
        if (amount == TAmount.AdditiveIdentity) return value1;
        if (amount == TAmount.MultiplicativeIdentity) return value2;

        TValue v1 = value1, v2 = value2, t1 = tangent1, t2 = tangent2;
        TAmount s = amount, sSquared = s * s, sCubed = sSquared * s;

        //(2 * v1 - 2 * v2 + t2 + t1) * sCubed + (3 * v2 - 3 * v1 - 2 * t1 - t2) * sSquared + t1 * s + v1
        return (v1 * TAmount.CreateChecked(3) - v2 * TAmount.CreateChecked(2) + t2 + t1) * sCubed + (v2 * TAmount.CreateChecked(3) - v1 * TAmount.CreateChecked(3) - t1 * TAmount.CreateChecked(2) - t2) * sSquared + t1 * s + v1;
    }
    public static float Hermite(float value1, float tangent1, float value2, float tangent2, float amount) =>
        Hermite<float, float>(value1, tangent1, value2, tangent2, amount);

    public static TValue SmoothStep<TValue, TAmount>(TValue value1, TValue value2, TAmount amount)
        where TValue : IAdditiveIdentity<TValue, TValue>, IAdditionOperators<TValue, TValue, TValue>, 
        ISubtractionOperators<TValue, TValue, TValue>, IMultiplyOperators<TValue, TAmount, TValue>
        where TAmount : INumber<TAmount>
    {
        TAmount result = Clamp(amount, TAmount.AdditiveIdentity, TAmount.AdditiveIdentity);
        return Hermite(value1, TValue.AdditiveIdentity, value2, TValue.AdditiveIdentity, result);
    }
    public static float SmoothStep(float value1, float value2, float amount) =>
        SmoothStep<float, float>(value1, value2, amount);

    public static TValue Barycentric<TValue, TAmount>(TValue value1, TValue value2, TValue value3, TAmount amount1, TAmount amount2) 
        where TValue : IAdditionOperators<TValue, TValue, TValue>, ISubtractionOperators<TValue, TValue, TValue>, 
        IMultiplyOperators<TValue, TAmount, TValue>
        where TAmount : INumber<TAmount>
        => value1 + (value2 - value1) * amount1 + (value3 - value1) * amount2;
    public static float Barycentric(float value1, float value2, float value3, float amount1, float amount2) =>
        Barycentric<float, float>(value1, value2, value3, amount1, amount2);

    public static TValue CatmullRom<TValue, TAmount>(TValue value1, TValue value2, TValue value3, TValue value4, TAmount amount)
        where TValue : IAdditionOperators<TValue, TValue, TValue>, ISubtractionOperators<TValue, TValue, TValue>,
        IMultiplyOperators<TValue, TAmount, TValue>
        where TAmount : INumber<TAmount>
    {
        TAmount amountSquared = amount * amount;
        TAmount amountCubed = amountSquared * amount;

        /*(float)(0.5 * (2.0 * value2 + (value3 - value1) * amount +
          (2.0 * value1 - 5.0 * value2 + 4.0 * value3 - value4) * amountSquared +
          (3.0 * value2 - value1 - 3.0 * value3 + value4) * amountCubed));*/
        return (value2 * TAmount.CreateChecked(2) +
                (value3 - value1) * amount +
                (value1 * TAmount.CreateChecked(2) - value2 * TAmount.CreateChecked(5) +
                    value3 * TAmount.CreateChecked(4) - value4) * amountSquared +
                (value2 * TAmount.CreateChecked(3) - value1 - value3 * TAmount.CreateChecked(3) + value4) *
                amountCubed) * TAmount.CreateChecked(0.5f);
    }
    public static float CatmullRom(float value1, float value2, float value3, float value4, float amount)
        => CatmullRom<float, float>(value1, value2, value3, value4, amount);

    public static bool IsPowerOfTwo<T>(T value) where T : IBinaryInteger<T> => 
        value > T.AdditiveIdentity && (value & (value - T.AdditiveIdentity)) == T.AdditiveIdentity;
}