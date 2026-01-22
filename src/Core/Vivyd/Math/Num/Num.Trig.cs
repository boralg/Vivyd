namespace Vivyd;

public static partial class Num
{
    public static float Sin(float x) => MathF.Sin(x);

    public static float Cos(float x) => MathF.Cos(x);
    
    public static float Tan(float x) => MathF.Tan(x);
    
    public static float Asin(float x) => MathF.Asin(x);
    
    public static float Acos(float x) => MathF.Acos(x);
    
    public static float Atan(float x) => MathF.Atan(x);
    
    public static float Atan2(float y, float x) => MathF.Atan2(y, x);
    
    public static (float sin, float cos) SinCos(float x) => MathF.SinCos(x);
}