// Copyright (c) 2026 boralg
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.
//
// -----------------------------------------------------------------------------------
// This code is based on the Stride.Core.Mathematics project.
// https://github.com/stride3d/stride/tree/master/sources/core/Stride.Core.Mathematics
// -----------------------------------------------------------------------------------
//
// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
//
// -----------------------------------------------------------------------------
// Original code from SlimMath project. http://code.google.com/p/slimmath/
// Greetings to SlimDX Group. Original code published with the following license:
// -----------------------------------------------------------------------------
/*
* Copyright (c) 2007-2011 SlimDX Group
* 
* Permission is hereby granted, free of charge, to any person obtaining a copy
* of this software and associated documentation files (the "Software"), to deal
* in the Software without restriction, including without limitation the rights
* to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
* copies of the Software, and to permit persons to whom the Software is
* furnished to do so, subject to the following conditions:
* 
* The above copyright notice and this permission notice shall be included in
* all copies or substantial portions of the Software.
* 
* THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
* IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
* FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
* AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
* LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
* OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
* THE SOFTWARE.
*/

namespace Vivyd;

/// <summary>
/// Common utility methods for math operations.
/// </summary>
public static class MathUtil
{
    /// <summary>
    /// The value for which all absolute numbers smaller than are considered equal to zero.
    /// </summary>
    public const float ZeroTolerance = 1e-6f; // Value a 8x higher than 1.19209290E-07F

    /// <summary>
    /// A value specifying the approximation of π which is 180 degrees.
    /// </summary>
    public const float Pi = (float)Math.PI;

    /// <summary>
    /// A value specifying the approximation of 2π which is 360 degrees.
    /// </summary>
    public const float TwoPi = (float)(2 * Math.PI);

    /// <summary>
    /// A value specifying the approximation of π/2 which is 90 degrees.
    /// </summary>
    public const float PiOverTwo = (float)(Math.PI / 2);

    /// <summary>
    /// A value specifying the approximation of π/4 which is 45 degrees.
    /// </summary>
    public const float PiOverFour = (float)(Math.PI / 4);

    /// <summary>
    /// Determines whether the specified value is close to zero (0.0f).
    /// </summary>
    /// <param name="a">The floating value.</param>
    /// <returns><c>true</c> if the specified value is close to zero (0.0f); otherwise, <c>false</c>.</returns>
    public static bool IsZero(float a) => Math.Abs(a) < ZeroTolerance;

    /// <summary>
    /// Determines whether the specified value is close to one (1.0f).
    /// </summary>
    /// <param name="a">The floating value.</param>
    /// <returns><c>true</c> if the specified value is close to one (1.0f); otherwise, <c>false</c>.</returns>
    public static bool IsOne(float a) => IsZero(a - 1.0f);

    /// <summary>
    /// Checks if a - b are equal within a float epsilon.
    /// </summary>
    /// <param name="a">The left value to compare.</param>
    /// <param name="b">The right value to compare.</param>
    /// <param name="epsilon">Epsilon value</param>
    /// <returns><c>true</c> if a almost equal to b within a float epsilon, <c>false</c> otherwise</returns>
    public static bool Equals(float a, float b, float epsilon = ZeroTolerance)
    {
        float num = a - b;
        return ((-epsilon <= num) && (num <= epsilon));
    }

    /// <summary>
    /// Converts revolutions to degrees.
    /// </summary>
    /// <param name="revolutions">The value to convert.</param>
    /// <returns>The converted value.</returns>
    public static float RevolutionsToDegrees(float revolutions) => revolutions * 360.0f;

    /// <summary>
    /// Converts revolutions to radians.
    /// </summary>
    /// <param name="revolutions">The value to convert.</param>
    /// <returns>The converted value.</returns>
    public static float RevolutionsToRadians(float revolutions) => revolutions * TwoPi;

    /// <summary>
    /// Converts degrees to revolutions.
    /// </summary>
    /// <param name="degrees">The value to convert.</param>
    /// <returns>The converted value.</returns>
    public static float DegreesToRevolutions(float degrees) => degrees / 360.0f;

    /// <summary>
    /// Converts degrees to radians.
    /// </summary>
    /// <param name="degrees">The value to convert.</param>
    /// <returns>The converted value.</returns>
    public static float DegreesToRadians(float degrees) => degrees * (Pi / 180.0f);

    /// <summary>
    /// Converts radians to revolutions.
    /// </summary>
    /// <param name="radians">The value to convert.</param>
    /// <returns>The converted value.</returns>
    public static float RadiansToRevolutions(float radians) => radians / TwoPi;

    /// <summary>
    /// Converts radians to degrees.
    /// </summary>
    /// <param name="radians">The value to convert.</param>
    /// <returns>The converted value.</returns>
    public static float RadiansToDegrees(float radians) => radians * (180.0f / Pi);

    /// <summary>
    /// Inverse-interpolates a value linearly.
    /// </summary>
    /// <param name="min">Minimum value that takes place in inverse-interpolation.</param>
    /// <param name="max">Maximum value that takes place in inverse-interpolation.</param>
    /// <param name="value">Value to get inverse interpolation.</param>
    /// <returns>Returns an inverse-linearly interpolated coeficient.</returns>
    public static float InverseLerp(float min, float max, float value)
    {
        if (IsZero(Math.Abs(max - min)))
            return float.NaN;
        return (value - min) / (max - min);
    }

    /// <summary>
    /// Interpolates between two values using a linear function by a given amount.
    /// </summary>
    /// <param name="from">Value to interpolate from.</param>
    /// <param name="to">Value to interpolate to.</param>
    /// <param name="amount">Interpolation amount.</param>
    /// <returns>The result of linear interpolation of values based on the amount.</returns>
    public static float Lerp(float from, float to, float amount) => (1 - amount) * from + amount * to;

    public static float Map(float x, float x1, float y1, float x2, float y2) => Lerp(y1, y2, (x - x1) / (x2 - x1));

    /// <summary>
    /// Interpolates between two values using a linear function by a given amount.
    /// </summary>
    /// <param name="from">Value to interpolate from.</param>
    /// <param name="to">Value to interpolate to.</param>
    /// <param name="amount">Interpolation amount.</param>
    /// <returns>The result of linear interpolation of values based on the amount.</returns>
    public static byte Lerp(byte from, byte to, float amount) => (byte)Lerp((float)from, to, amount);

    /// <summary>
    /// Performs smooth (cubic Hermite) interpolation between 0 and 1.
    /// </summary>
    /// <param name="amount">Value between 0 and 1 indicating interpolation amount.</param>
    public static float SmoothStep(float amount) =>
        (amount <= 0) ? 0
        : (amount >= 1) ? 1
        : amount * amount * (3 - (2 * amount));

    /// <summary>
    /// Performs a smooth(er) interpolation between 0 and 1 with 1st and 2nd order derivatives of zero at endpoints.
    /// </summary>
    /// <param name="amount">Value between 0 and 1 indicating interpolation amount.</param>
    public static float SmootherStep(float amount) =>
        (amount <= 0) ? 0
        : (amount >= 1) ? 1
        : amount * amount * amount * (amount * ((amount * 6) - 15) + 10);

    /// <summary>
    /// Determines whether the value is inside the given range (inclusively).
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="min">The minimum value of the range.</param>
    /// <param name="max">The maximum value of the range.</param>
    /// <returns><c>true</c> if value is inside the specified range; otherwise, <c>false</c>.</returns>
    public static bool IsInRange(float value, float min, float max) => min <= value && value <= max;

    /// <summary>
    /// Determines whether the value is inside the given range (inclusively).
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="min">The minimum value of the range.</param>
    /// <param name="max">The maximum value of the range.</param>
    /// <returns><c>true</c> if value is inside the specified range; otherwise, <c>false</c>.</returns>
    public static bool IsInRange(int value, int min, int max) => min <= value && value <= max;

    /// <summary>
    /// Determines whether the specified x is pow2.
    /// </summary>
    /// <param name="x">The x.</param>
    /// <returns><c>true</c> if the specified x is pow2; otherwise, <c>false</c>.</returns>
    public static bool IsPow2(int x) => ((x != 0) && (x & (x - 1)) == 0);

    /// <summary>
    /// Converts a float value from sRGB to linear.
    /// </summary>
    /// <param name="sRgbValue">The sRGB value.</param>
    /// <returns>A linear value.</returns>
    public static float SRgbToLinear(float sRgbValue)
    {
        if (sRgbValue < 0.04045f) return sRgbValue / 12.92f;
        return (float)Math.Pow((sRgbValue + 0.055) / 1.055, 2.4);
    }

    /// <summary>
    /// Converts a float value from linear to sRGB.
    /// </summary>
    /// <param name="linearValue">The linear value.</param>
    /// <returns>The encoded sRGB value.</returns>
    public static float LinearToSRgb(float linearValue)
    {
        if (linearValue < 0.0031308f) return linearValue * 12.92f;
        return (float)(1.055 * Math.Pow(linearValue, 1 / 2.4) - 0.055);
    }

    /// <summary>
    /// Get the next power of two of an integer.
    /// </summary>
    /// <param name="x">The size.</param>
    /// <returns>System.Int32.</returns>
    public static int NextPow2(int x)
    {
        if (x < 0)
            return 0;

        x--;
        x |= x >> 1;
        x |= x >> 2;
        x |= x >> 4;
        x |= x >> 8;
        x |= x >> 16;
        return x + 1;
    }

    /// <summary>
    /// Get the next power of two for a size.
    /// </summary>
    /// <param name="size">The size.</param>
    /// <returns>System.Int32.</returns>
    public static float NextPow2(float size) => (float)Math.Pow(2, Math.Ceiling(Math.Log(size, 2)));

    /// <summary>
    /// Get the previous power of two of the provided integer.
    /// </summary>
    /// <param name="size">The value</param>
    public static int PreviousPow2(int size) => 1 << (int)Math.Floor(Math.Log(size, 2));

    /// <summary>
    /// Get the previous power of two of the provided float.
    /// </summary>
    /// <param name="size">The value</param>
    public static float PreviousPow2(float size) => (float)Math.Pow(2, Math.Floor(Math.Log(size, 2)));

    /// <summary>
    /// Snaps a value to the nearest interval.
    /// </summary>
    /// <param name="value">The value to snap.</param>
    /// <param name="gap">The interval gap.</param>
    /// <returns>The nearest interval to the provided value.</returns>
    public static float Snap(float value, float gap)
    {
        if (gap == 0) return value;
        return MathF.Round((value / gap), MidpointRounding.AwayFromZero) * gap;
    }

    /// <summary>
    /// Snaps a value to the nearest interval.
    /// </summary>
    /// <param name="value">The value to snap.</param>
    /// <param name="gap">The interval gap.</param>
    /// <returns>The nearest interval to the provided value.</returns>
    public static double Snap(double value, double gap)
    {
        if (gap == 0) return value;
        return Math.Round((value / gap), MidpointRounding.AwayFromZero) * gap;
    }

    /// <summary>
    /// Snaps all vector components to the nearest interval.
    /// </summary>
    /// <param name="value">The vector to snap.</param>
    /// <param name="gap">The interval gap.</param>
    /// <returns>A vector which components are snapped to the nearest interval.</returns>
    public static Vector2 Snap(Vector2 value, float gap)
    {
        if (gap == 0) return value;

        return new Vector2(
            MathF.Round((value.X / gap), MidpointRounding.AwayFromZero) * gap,
            MathF.Round((value.Y / gap), MidpointRounding.AwayFromZero) * gap);
    }

    /// <summary>
    /// Snaps all vector components to the nearest interval.
    /// </summary>
    /// <param name="value">The vector to snap.</param>
    /// <param name="gap">The interval gap.</param>
    /// <returns>A vector which components are snapped to the nearest interval.</returns>
    public static Vector3 Snap(Vector3 value, float gap)
    {
        if (gap == 0) return value;

        return new Vector3(
            MathF.Round((value.X / gap), MidpointRounding.AwayFromZero) * gap,
            MathF.Round((value.Y / gap), MidpointRounding.AwayFromZero) * gap,
            MathF.Round((value.Z / gap), MidpointRounding.AwayFromZero) * gap);
    }

    /// <summary>
    /// Snaps all vector components to the nearest interval.
    /// </summary>
    /// <param name="value">The vector to snap.</param>
    /// <param name="gap">The interval gap.</param>
    /// <returns>A vector which components are snapped to the nearest interval.</returns>
    public static Vector4 Snap(Vector4 value, float gap)
    {
        if (gap == 0) return value;

        return new Vector4(
            MathF.Round((value.X / gap), MidpointRounding.AwayFromZero) * gap,
            MathF.Round((value.Y / gap), MidpointRounding.AwayFromZero) * gap,
            MathF.Round((value.Z / gap), MidpointRounding.AwayFromZero) * gap,
            MathF.Round((value.W / gap), MidpointRounding.AwayFromZero) * gap);
    }

    /// <summary>
    /// Computes standard mathematical modulo (as opposed to remainder).
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="divisor">The divisor.</param>
    /// <returns>A value between 0 and divisor. The result will have the same sign as divisor.</returns>
    public static float Mod(float value, float divisor) => ((value % divisor) + divisor) % divisor;

    public static float AngleDistance(float source, float target)
    {
        target = Mod(target, TwoPi);
        source = Mod(source, TwoPi);

        var sign = 1;
        if (target < source)
        {
            (target, source) = (source, target);
            sign = -1;
        }

        var diff1 = target - source;
        var diff2 = diff1 - TwoPi;

        if (diff1 < -diff2)
            return sign * diff1;

        return sign * diff2;
    }
}