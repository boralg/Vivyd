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
// Copyright (c) 2010-2011 SharpDX - Alexandre Mutel
// 
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
// 
// The above copyright notice and this permission notice shall be included in
// all copies or substantial portions of the Software.
// 
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
// THE SOFTWARE.

using System.Globalization;
using System.Runtime.InteropServices;

namespace Vivyd;

/// <summary>
/// Represents a four dimensional mathematical vector with integer components.
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct Int4 : IEquatable<Int4>, IFormattable
{
    /// <summary>
    /// A <see cref = "Int4" /> with all of its components set to zero.
    /// </summary>
    public static readonly Int4 Zero;

    /// <summary>
    /// The X unit <see cref = "Int4" /> (1, 0, 0, 0).
    /// </summary>
    public static readonly Int4 UnitX = new(1, 0, 0, 0);

    /// <summary>
    /// The Y unit <see cref = "Int4" /> (0, 1, 0, 0).
    /// </summary>
    public static readonly Int4 UnitY = new(0, 1, 0, 0);

    /// <summary>
    /// The Z unit <see cref = "Int4" /> (0, 0, 1, 0).
    /// </summary>
    public static readonly Int4 UnitZ = new(0, 0, 1, 0);

    /// <summary>
    /// The W unit <see cref = "Int4" /> (0, 0, 0, 1).
    /// </summary>
    public static readonly Int4 UnitW = new(0, 0, 0, 1);

    /// <summary>
    /// A <see cref = "Int4" /> with all of its components set to one.
    /// </summary>
    public static readonly Int4 One = new(1, 1, 1, 1);

    /// <summary>
    /// The X component of the vector.
    /// </summary>
    public int X;

    /// <summary>
    /// The Y component of the vector.
    /// </summary>
    public int Y;

    /// <summary>
    /// The Z component of the vector.
    /// </summary>
    public int Z;

    /// <summary>
    /// The W component of the vector.
    /// </summary>
    public int W;

    /// <summary>
    /// Initializes a new instance of the <see cref = "Int4" /> struct.
    /// </summary>
    /// <param name = "value">The value that will be assigned to all components.</param>
    public Int4(int value)
    {
        X = value;
        Y = value;
        Z = value;
        W = value;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref = "Int4" /> struct.
    /// </summary>
    /// <param name = "x">Initial value for the X component of the vector.</param>
    /// <param name = "y">Initial value for the Y component of the vector.</param>
    /// <param name = "z">Initial value for the Z component of the vector.</param>
    /// <param name = "w">Initial value for the W component of the vector.</param>
    public Int4(int x, int y, int z, int w)
    {
        X = x;
        Y = y;
        Z = z;
        W = w;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref = "Int4" /> struct.
    /// </summary>
    /// <param name = "values">The values to assign to the X, Y, Z, and W components of the vector. This must be an array with four elements.</param>
    /// <exception cref = "ArgumentNullException">Thrown when <paramref name = "values" /> is <c>null</c>.</exception>
    /// <exception cref = "ArgumentOutOfRangeException">Thrown when <paramref name = "values" /> contains more or less than four elements.</exception>
    public Int4(int[] values)
    {
        if (values == null)
            throw new ArgumentNullException(nameof(values));
        if (values.Length != 4)
            throw new ArgumentOutOfRangeException(nameof(values), "There must be four and only four input values for Int4.");

        X = values[0];
        Y = values[1];
        Z = values[2];
        W = values[3];
    }

    /// <summary>
    /// Gets or sets the component at the specified index.
    /// </summary>
    /// <value>The value of the X, Y, Z, or W component, depending on the index.</value>
    /// <param name = "index">The index of the component to access. Use 0 for the X component, 1 for the Y component, 2 for the Z component, and 3 for the W component.</param>
    /// <returns>The value of the component at the specified index.</returns>
    /// <exception cref = "System.ArgumentOutOfRangeException">Thrown when the <paramref name = "index" /> is out of the range [0, 3].</exception>
    public int this[int index]
    {
        readonly get =>
            index switch
            {
                0 => X,
                1 => Y,
                2 => Z,
                3 => W,
                _ => throw new ArgumentOutOfRangeException(nameof(index), "Indices for Int4 run from 0 to 3, inclusive.")
            };

        set
        {
            switch (index)
            {
                case 0:
                    X = value;
                    break;
                case 1:
                    Y = value;
                    break;
                case 2:
                    Z = value;
                    break;
                case 3:
                    W = value;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(index), "Indices for Int4 run from 0 to 3, inclusive.");
            }
        }
    }

    /// <summary>
    /// Calculates the length of the vector.
    /// </summary>
    /// <returns>The length of the vector.</returns>
    /// <remarks>
    /// <see cref="Int4.LengthSquared"/> may be preferred when only the relative length is needed
    /// and speed is of the essence.
    /// </remarks>
    public readonly int Length() => (int)Math.Sqrt((X * X) + (Y * Y) + (Z * Z) + (W * W));

    /// <summary>
    /// Calculates the squared length of the vector.
    /// </summary>
    /// <returns>The squared length of the vector.</returns>
    /// <remarks>
    /// This method may be preferred to <see cref="Int4.Length"/> when only a relative length is needed
    /// and speed is of the essence.
    /// </remarks>
    public readonly int LengthSquared() => (X * X) + (Y * Y) + (Z * Z) + (W * W);

    /// <summary>
    /// Creates an array containing the elements of the vector.
    /// </summary>
    /// <returns>A four-element array containing the components of the vector.</returns>
    public readonly int[] ToArray() => new[] { X, Y, Z, W };

    /// <summary>
    /// Adds two vectors.
    /// </summary>
    /// <param name = "left">The first vector to add.</param>
    /// <param name = "right">The second vector to add.</param>
    /// <param name = "result">When the method completes, contains the sum of the two vectors.</param>
    public static void Add(in Int4 left, in Int4 right, out Int4 result) => result = new Int4(left.X + right.X, left.Y + right.Y, left.Z + right.Z, left.W + right.W);

    /// <summary>
    /// Adds two vectors.
    /// </summary>
    /// <param name = "left">The first vector to add.</param>
    /// <param name = "right">The second vector to add.</param>
    /// <returns>The sum of the two vectors.</returns>
    public static Int4 Add(Int4 left, Int4 right) => new(left.X + right.X, left.Y + right.Y, left.Z + right.Z, left.W + right.W);

    /// <summary>
    /// Subtracts two vectors.
    /// </summary>
    /// <param name = "left">The first vector to subtract.</param>
    /// <param name = "right">The second vector to subtract.</param>
    /// <param name = "result">When the method completes, contains the difference of the two vectors.</param>
    public static void Subtract(in Int4 left, in Int4 right, out Int4 result) => result = new Int4(left.X - right.X, left.Y - right.Y, left.Z - right.Z, left.W - right.W);

    /// <summary>
    /// Subtracts two vectors.
    /// </summary>
    /// <param name = "left">The first vector to subtract.</param>
    /// <param name = "right">The second vector to subtract.</param>
    /// <returns>The difference of the two vectors.</returns>
    public static Int4 Subtract(Int4 left, Int4 right) => new(left.X - right.X, left.Y - right.Y, left.Z - right.Z, left.W - right.W);

    /// <summary>
    /// Scales a vector by the given value.
    /// </summary>
    /// <param name = "value">The vector to scale.</param>
    /// <param name = "scale">The amount by which to scale the vector.</param>
    /// <param name = "result">When the method completes, contains the scaled vector.</param>
    public static void Multiply(in Int4 value, int scale, out Int4 result) => result = new Int4(value.X * scale, value.Y * scale, value.Z * scale, value.W * scale);

    /// <summary>
    /// Scales a vector by the given value.
    /// </summary>
    /// <param name = "value">The vector to scale.</param>
    /// <param name = "scale">The amount by which to scale the vector.</param>
    /// <returns>The scaled vector.</returns>
    public static Int4 Multiply(Int4 value, int scale) => new(value.X * scale, value.Y * scale, value.Z * scale, value.W * scale);

    /// <summary>
    /// Multiplies two vectors component-wise.
    /// </summary>
    /// <param name="left">The first vector to multiply.</param>
    /// <param name="right">The second vector to multiply.</param>
    /// <param name="result">When the method completes, contains the product vector.</param>
    public static void Multiply(in Int4 left, in Int4 right, out Int4 result) => result = new Int4(left.X * right.X, left.Y * right.Y, left.Z * right.Z, left.W * right.W);

    /// <summary>
    /// Multiplies two vectors component-wise.
    /// </summary>
    /// <param name="left">The first vector to multiply.</param>
    /// <param name="right">The second vector to multiply.</param>
    /// <returns>The product vector.</returns>
    public static Int4 Multiply(Int4 left, Int4 right) => new(left.X * right.X, left.Y * right.Y, left.Z * right.Z, left.W * right.W);

    /// <summary>
    /// Scales a vector by the given value.
    /// </summary>
    /// <param name = "value">The vector to scale.</param>
    /// <param name = "scale">The amount by which to scale the vector.</param>
    /// <param name = "result">When the method completes, contains the scaled vector.</param>
    public static void Divide(in Int4 value, int scale, out Int4 result) => result = new Int4(value.X / scale, value.Y / scale, value.Z / scale, value.W / scale);

    /// <summary>
    /// Scales a vector by the given value.
    /// </summary>
    /// <param name = "value">The vector to scale.</param>
    /// <param name = "scale">The amount by which to scale the vector.</param>
    /// <returns>The scaled vector.</returns>
    public static Int4 Divide(Int4 value, int scale) => new(value.X / scale, value.Y / scale, value.Z / scale, value.W / scale);

    /// <summary>
    /// Reverses the direction of a given vector.
    /// </summary>
    /// <param name = "value">The vector to negate.</param>
    /// <param name = "result">When the method completes, contains a vector facing in the opposite direction.</param>
    public static void Negate(in Int4 value, out Int4 result) => result = new Int4(-value.X, -value.Y, -value.Z, -value.W);

    /// <summary>
    /// Reverses the direction of a given vector.
    /// </summary>
    /// <param name = "value">The vector to negate.</param>
    /// <returns>A vector facing in the opposite direction.</returns>
    public static Int4 Negate(Int4 value) => new(-value.X, -value.Y, -value.Z, -value.W);

    /// <summary>
    /// Restricts a value to be within a specified range.
    /// </summary>
    /// <param name = "value">The value to clamp.</param>
    /// <param name = "min">The minimum value.</param>
    /// <param name = "max">The maximum value.</param>
    /// <param name = "result">When the method completes, contains the clamped value.</param>
    public static void Clamp(in Int4 value, in Int4 min, in Int4 max, out Int4 result)
    {
        int x = value.X;
        x = (x > max.X) ? max.X : x;
        x = (x < min.X) ? min.X : x;

        int y = value.Y;
        y = (y > max.Y) ? max.Y : y;
        y = (y < min.Y) ? min.Y : y;

        int z = value.Z;
        z = (z > max.Z) ? max.Z : z;
        z = (z < min.Z) ? min.Z : z;

        int w = value.W;
        w = (w > max.W) ? max.W : w;
        w = (w < min.W) ? min.W : w;

        result = new Int4(x, y, z, w);
    }

    /// <summary>
    /// Restricts a value to be within a specified range.
    /// </summary>
    /// <param name = "value">The value to clamp.</param>
    /// <param name = "min">The minimum value.</param>
    /// <param name = "max">The maximum value.</param>
    /// <returns>The clamped value.</returns>
    public static Int4 Clamp(Int4 value, Int4 min, Int4 max)
    {
        Clamp(in value, in min, in max, out var result);
        return result;
    }

    /// <summary>
    /// Returns a vector containing the smallest components of the specified vectors.
    /// </summary>
    /// <param name = "left">The first source vector.</param>
    /// <param name = "right">The second source vector.</param>
    /// <param name = "result">When the method completes, contains an new vector composed of the largest components of the source vectors.</param>
    public static void Max(in Int4 left, in Int4 right, out Int4 result)
    {
        result.X = (left.X > right.X) ? left.X : right.X;
        result.Y = (left.Y > right.Y) ? left.Y : right.Y;
        result.Z = (left.Z > right.Z) ? left.Z : right.Z;
        result.W = (left.W > right.W) ? left.W : right.W;
    }

    /// <summary>
    /// Returns a vector containing the largest components of the specified vectors.
    /// </summary>
    /// <param name = "left">The first source vector.</param>
    /// <param name = "right">The second source vector.</param>
    /// <returns>A vector containing the largest components of the source vectors.</returns>
    public static Int4 Max(Int4 left, Int4 right)
    {
        Max(in left, in right, out var result);
        return result;
    }

    /// <summary>
    /// Returns a vector containing the smallest components of the specified vectors.
    /// </summary>
    /// <param name = "left">The first source vector.</param>
    /// <param name = "right">The second source vector.</param>
    /// <param name = "result">When the method completes, contains an new vector composed of the smallest components of the source vectors.</param>
    public static void Min(in Int4 left, in Int4 right, out Int4 result)
    {
        result.X = (left.X < right.X) ? left.X : right.X;
        result.Y = (left.Y < right.Y) ? left.Y : right.Y;
        result.Z = (left.Z < right.Z) ? left.Z : right.Z;
        result.W = (left.W < right.W) ? left.W : right.W;
    }

    /// <summary>
    /// Returns a vector containing the smallest components of the specified vectors.
    /// </summary>
    /// <param name = "left">The first source vector.</param>
    /// <param name = "right">The second source vector.</param>
    /// <returns>A vector containing the smallest components of the source vectors.</returns>
    public static Int4 Min(Int4 left, Int4 right)
    {
        Min(in left, in right, out var result);
        return result;
    }

    /// <summary>
    /// Adds two vectors.
    /// </summary>
    /// <param name = "left">The first vector to add.</param>
    /// <param name = "right">The second vector to add.</param>
    /// <returns>The sum of the two vectors.</returns>
    public static Int4 operator +(Int4 left, Int4 right) => new(left.X + right.X, left.Y + right.Y, left.Z + right.Z, left.W + right.W);

    /// <summary>
    /// Assert a vector (return it unchanged).
    /// </summary>
    /// <param name = "value">The vector to assert (unchange).</param>
    /// <returns>The asserted (unchanged) vector.</returns>
    public static Int4 operator +(Int4 value) => value;

    /// <summary>
    /// Subtracts two vectors.
    /// </summary>
    /// <param name = "left">The first vector to subtract.</param>
    /// <param name = "right">The second vector to subtract.</param>
    /// <returns>The difference of the two vectors.</returns>
    public static Int4 operator -(Int4 left, Int4 right) => new(left.X - right.X, left.Y - right.Y, left.Z - right.Z, left.W - right.W);

    /// <summary>
    /// Reverses the direction of a given vector.
    /// </summary>
    /// <param name = "value">The vector to negate.</param>
    /// <returns>A vector facing in the opposite direction.</returns>
    public static Int4 operator -(Int4 value) => new(-value.X, -value.Y, -value.Z, -value.W);

    /// <summary>
    /// Scales a vector by the given value.
    /// </summary>
    /// <param name = "value">The vector to scale.</param>
    /// <param name = "scale">The amount by which to scale the vector.</param>
    /// <returns>The scaled vector.</returns>
    public static Int4 operator *(int scale, Int4 value) => new(value.X * scale, value.Y * scale, value.Z * scale, value.W * scale);

    /// <summary>
    /// Scales a vector by the given value.
    /// </summary>
    /// <param name = "value">The vector to scale.</param>
    /// <param name = "scale">The amount by which to scale the vector.</param>
    /// <returns>The scaled vector.</returns>
    public static Int4 operator *(Int4 value, int scale) => new(value.X * scale, value.Y * scale, value.Z * scale, value.W * scale);

    /// <summary>
    /// Scales a vector by the given value.
    /// </summary>
    /// <param name = "value">The vector to scale.</param>
    /// <param name = "scale">The amount by which to scale the vector.</param>
    /// <returns>The scaled vector.</returns>
    public static Int4 operator /(in Int4 value, int scale) => new(value.X / scale, value.Y / scale, value.Z / scale, value.W / scale);

    /// <summary>
    /// Tests for equality between two objects.
    /// </summary>
    /// <param name = "left">The first value to compare.</param>
    /// <param name = "right">The second value to compare.</param>
    /// <returns><c>true</c> if <paramref name = "left" /> has the same value as <paramref name = "right" />; otherwise, <c>false</c>.</returns>
    public static bool operator ==(Int4 left, Int4 right) => left.Equals(right);

    /// <summary>
    /// Tests for inequality between two objects.
    /// </summary>
    /// <param name = "left">The first value to compare.</param>
    /// <param name = "right">The second value to compare.</param>
    /// <returns><c>true</c> if <paramref name = "left" /> has a different value than <paramref name = "right" />; otherwise, <c>false</c>.</returns>
    public static bool operator !=(Int4 left, Int4 right) => !left.Equals(right);

    /// <summary>
    /// Performs an explicit conversion from <see cref = "Int4" /> to <see cref = "Vector2" />.
    /// </summary>
    /// <param name = "value">The value.</param>
    /// <returns>The result of the conversion.</returns>
    public static explicit operator Vector2(Int4 value) => new(value.X, value.Y);

    /// <summary>
    /// Performs an explicit conversion from <see cref = "Int4" /> to <see cref = "Vector3" />.
    /// </summary>
    /// <param name = "value">The value.</param>
    /// <returns>The result of the conversion.</returns>
    public static explicit operator Vector3(Int4 value) => new(value.X, value.Y, value.Z);

    /// <summary>
    /// Performs an explicit conversion from <see cref = "Int4" /> to <see cref = "Vector4" />.
    /// </summary>
    /// <param name = "value">The value.</param>
    /// <returns>The result of the conversion.</returns>
    public static explicit operator Vector4(Int4 value) => new(value.X, value.Y, value.Z, value.W);

    /// <summary>
    /// Returns a <see cref = "string" /> that represents this instance.
    /// </summary>
    /// <returns>
    /// A <see cref = "string" /> that represents this instance.
    /// </returns>
    public readonly override string ToString() => string.Format(CultureInfo.CurrentCulture, "X:{0} Y:{1} Z:{2} W:{3}", X, Y, Z, W);

    /// <summary>
    /// Returns a <see cref = "string" /> that represents this instance.
    /// </summary>
    /// <param name = "format">The format.</param>
    /// <returns>
    /// A <see cref = "string" /> that represents this instance.
    /// </returns>
    public readonly string ToString(string? format)
    {
        if (format == null)
            return ToString();

        return string.Format(CultureInfo.CurrentCulture, "X:{0} Y:{1} Z:{2} W:{3}",
            X.ToString(format, CultureInfo.CurrentCulture),
            Y.ToString(format, CultureInfo.CurrentCulture),
            Z.ToString(format, CultureInfo.CurrentCulture),
            W.ToString(format, CultureInfo.CurrentCulture));
    }

    /// <summary>
    /// Returns a <see cref = "string" /> that represents this instance.
    /// </summary>
    /// <param name = "formatProvider">The format provider.</param>
    /// <returns>
    /// A <see cref = "string" /> that represents this instance.
    /// </returns>
    public readonly string ToString(IFormatProvider? formatProvider) => string.Format(formatProvider, "X:{0} Y:{1} Z:{2} W:{3}", X, Y, Z, W);

    /// <summary>
    /// Returns a <see cref = "string" /> that represents this instance.
    /// </summary>
    /// <param name = "format">The format.</param>
    /// <param name = "formatProvider">The format provider.</param>
    /// <returns>
    /// A <see cref = "string" /> that represents this instance.
    /// </returns>
    public readonly string ToString(string? format, IFormatProvider? formatProvider)
    {
        if (format == null)
            ToString(formatProvider);

        return string.Format(formatProvider, "X:{0} Y:{1} Z:{2} W:{3}", X.ToString(format, formatProvider),
            Y.ToString(format, formatProvider), Z.ToString(format, formatProvider),
            W.ToString(format, formatProvider));
    }

    /// <summary>
    /// Returns a hash code for this instance.
    /// </summary>
    /// <returns>
    /// A hash code for this instance, suitable for use in hashing algorithms and data structures like a hash table. 
    /// </returns>
    public readonly override int GetHashCode() => X.GetHashCode() + Y.GetHashCode() + Z.GetHashCode() + W.GetHashCode();

    /// <summary>
    /// Determines whether the specified <see cref = "Int4" /> is equal to this instance.
    /// </summary>
    /// <param name = "other">The <see cref = "Int4" /> to compare with this instance.</param>
    /// <returns>
    /// <c>true</c> if the specified <see cref = "Int4" /> is equal to this instance; otherwise, <c>false</c>.
    /// </returns>
    public readonly bool Equals(Int4 other) => other.X == X && other.Y == Y && other.Z == Z && other.W == W;

    /// <summary>
    /// Determines whether the specified <see cref = "object" /> is equal to this instance.
    /// </summary>
    /// <param name = "value">The <see cref = "object" /> to compare with this instance.</param>
    /// <returns>
    /// <c>true</c> if the specified <see cref = "object" /> is equal to this instance; otherwise, <c>false</c>.
    /// </returns>
    public readonly override bool Equals(object? value) => value is Int4 int4 && Equals(int4);

    /// <summary>
    /// Performs an implicit conversion from <see cref="int"/> array to <see cref="Int4"/>.
    /// </summary>
    /// <param name="input">The input.</param>
    /// <returns>The result of the conversion.</returns>
    public static implicit operator Int4(int[] input) => new(input);

    /// <summary>
    /// Performs an implicit conversion from <see cref="Int4"/> to <see cref="int"/> array.
    /// </summary>
    /// <param name="input">The input.</param>
    /// <returns>The result of the conversion.</returns>
    public static implicit operator int[](Int4 input) => input.ToArray();
}