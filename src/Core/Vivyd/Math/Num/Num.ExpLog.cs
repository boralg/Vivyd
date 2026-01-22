using System.Numerics;

namespace Vivyd;

public static partial class Num
{
    public static T Pow<T>(T x, uint p) where T : IMultiplicativeIdentity<T, T>, IMultiplyOperators<T, T, T>
    {
        T ret = T.MultiplicativeIdentity;

        while (p != 0)
        {
            if ((p & 1) == 1)
                ret *= x;

            x *= x;
            p >>= 1;
        }

        return ret;
    }

    public static float Pow(float x, float p) => MathF.Pow(x, p);

    public static float Sqrt(float x) => MathF.Sqrt(x);

    public static float Exp(float x) => MathF.Exp(x);

    public static float Log(float x) => MathF.Log(x);
    public static float Log(float x, float b) => MathF.Log(x, b);

    public static float Log2(float x) => MathF.Log2(x);

    public static int ILog2(float x) => MathF.ILogB(x);

    public static float Log10(float x) => MathF.Log10(x);
}