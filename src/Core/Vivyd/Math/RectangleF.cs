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
// Copyright (c) 2010-2013 SharpDX - Alexandre Mutel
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
/// Stores the location and size of a rectangular region.
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct RectangleF : IEquatable<RectangleF>
{
    /// <summary>
    /// An empty rectangle
    /// </summary>
    public static readonly RectangleF Empty;

    /// <summary>
    /// Initializes a new instance of the <see cref="RectangleF"/> struct.
    /// </summary>
    /// <param name="x">The left.</param>
    /// <param name="y">The top.</param>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    public RectangleF(float x, float y, float width, float height)
    {
        this.X = x;
        this.Y = y;
        this.Width = width;
        this.Height = height;
    }

    public RectangleF(Vector2 bottomLeft, Vector2 topRight)
    {
        X = bottomLeft.X;
        Y = bottomLeft.Y;
        Width = topRight.X - bottomLeft.X;
        Height = topRight.Y - bottomLeft.Y;
    }

    /// <summary>
    /// Gets or sets the X position of the left edge.
    /// </summary>
    /// <value>The left.</value>
    public float Left
    {
        readonly get => X;
        set => X = value;
    }

    /// <summary>
    /// Gets or sets the top.
    /// </summary>
    /// <value>The top.</value>
    public float Top
    {
        readonly get => Y;
        set => Y = value;
    }

    /// <summary>
    /// Gets the right.
    /// </summary>
    /// <value>The right.</value>
    public readonly float Right => X + Width;

    /// <summary>
    /// Gets the bottom.
    /// </summary>
    /// <value>The bottom.</value>
    public readonly float Bottom => Y + Height;

    /// <summary>
    /// Gets or sets the X position.
    /// </summary>
    /// <value>The X position.</value>
    /// <userdoc>The beginning of the rectangle along the Ox axis.</userdoc>
    public float X;

    /// <summary>
    /// Gets or sets the Y position.
    /// </summary>
    /// <value>The Y position.</value>
    /// <userdoc>The beginning of the rectangle along the Oy axis.</userdoc>
    public float Y;

    /// <summary>
    /// Gets or sets the width.
    /// </summary>
    /// <value>The width.</value>
    /// <userdoc>The width of the rectangle.</userdoc>
    public float Width;

    /// <summary>
    /// Gets or sets the height.
    /// </summary>
    /// <value>The height.</value>
    /// <userdoc>The height of the rectangle.</userdoc>
    public float Height;

    /// <summary>
    /// Gets or sets the location.
    /// </summary>
    /// <value>
    /// The location.
    /// </value>
    public Vector2 Location
    {
        readonly get => new(X, Y);
        set
        {
            X = value.X;
            Y = value.Y;
        }
    }

    /// <summary>
    /// Gets the point that specifies the center of the rectangle.
    /// </summary>
    /// <value>
    /// The center.
    /// </value>
    public readonly Vector2 Center => new(X + (Width / 2), Y + (Height / 2));

    /// <summary>
    /// Gets a value that indicates whether the rectangle is empty.
    /// </summary>
    /// <value>
    ///   <c>true</c> if [is empty]; otherwise, <c>false</c>.
    /// </value>
    public readonly bool IsEmpty => (Width == 0.0f) && (Height == 0.0f) && (X == 0.0f) && (Y == 0.0f);

    /// <summary>
    /// Gets or sets the size of the rectangle.
    /// </summary>
    /// <value>The size of the rectangle.</value>
    public Vector2 Size
    {
        readonly get => new(Width, Height);
        set
        {
            Width = value.X;
            Height = value.Y;
        }
    }

    /// <summary>
    /// Gets the position of the top-left corner of the rectangle.
    /// </summary>
    /// <value>The top-left corner of the rectangle.</value>
    public readonly Vector2 TopLeft => new(X, Y);

    /// <summary>
    /// Gets the position of the top-right corner of the rectangle.
    /// </summary>
    /// <value>The top-right corner of the rectangle.</value>
    public readonly Vector2 TopRight => new(Right, Y);

    /// <summary>
    /// Gets the position of the bottom-left corner of the rectangle.
    /// </summary>
    /// <value>The bottom-left corner of the rectangle.</value>
    public readonly Vector2 BottomLeft => new(X, Bottom);

    /// <summary>
    /// Gets the position of the bottom-right corner of the rectangle.
    /// </summary>
    /// <value>The bottom-right corner of the rectangle.</value>
    public readonly Vector2 BottomRight => new(Right, Bottom);

    /// <summary>Changes the position of the rectangle.</summary>
    /// <param name="amount">The values to adjust the position of the rectangle by.</param>
    public void Offset(Int2 amount) => Offset(amount.X, amount.Y);

    /// <summary>Changes the position of the rectangle.</summary>
    /// <param name="amount">The values to adjust the position of the rectangle by.</param>
    public void Offset(Vector2 amount) => Offset(amount.X, amount.Y);

    /// <summary>Changes the position of the rectangle.</summary>
    /// <param name="offsetX">Change in the x-position.</param>
    /// <param name="offsetY">Change in the y-position.</param>
    public void Offset(float offsetX, float offsetY)
    {
        X += offsetX;
        Y += offsetY;
    }

    /// <summary>Pushes the edges of the rectangle out by the horizontal and vertical values specified.</summary>
    /// <param name="horizontalAmount">Value to push the sides out by.</param>
    /// <param name="verticalAmount">Value to push the top and bottom out by.</param>
    public void Inflate(float horizontalAmount, float verticalAmount)
    {
        X -= horizontalAmount;
        Y -= verticalAmount;
        Width += horizontalAmount * 2;
        Height += verticalAmount * 2;
    }

    /// <summary>Determines whether this rectangle contains a specified point.</summary>
    /// <param name="value">The point to evaluate.</param>
    /// <param name="result">true if the specified point is contained within this rectangle; false otherwise.</param>
    public readonly void Contains(in Vector2 value, out bool result) => result = value.X >= this.X && value.X <= Right && value.Y >= this.Y && value.Y <= Bottom;

    /// <summary>Determines whether this rectangle entirely contains a specified rectangle.</summary>
    /// <param name="value">The rectangle to evaluate.</param>
    public readonly bool Contains(Rectangle value) => (X <= value.X) && (value.Right <= Right) && (Y <= value.Y) && (value.Bottom <= Bottom);

    /// <summary>Determines whether this rectangle entirely contains a specified rectangle.</summary>
    /// <param name="value">The rectangle to evaluate.</param>
    /// <param name="result">true if this rectangle entirely contains the specified rectangle, or false if not.</param>
    public readonly void Contains(in RectangleF value, out bool result) => result = (X <= value.X) && (value.Right <= Right) && (Y <= value.Y) && (value.Bottom <= Bottom);

    /// <summary>
    /// Checks, if specified point is inside <see cref="RectangleF"/>.
    /// </summary>
    /// <param name="x">X point coordinate.</param>
    /// <param name="y">Y point coordinate.</param>
    /// <returns><c>true</c> if point is inside <see cref="RectangleF"/>, otherwise <c>false</c>.</returns>
    public bool Contains(float x, float y) => x >= this.X && x <= Right && y >= this.Y && y <= Bottom;

    /// <summary>
    /// Checks, if specified <see cref="Vector2"/> is inside <see cref="RectangleF"/>.
    /// </summary>
    /// <param name="vector2D">Coordinate <see cref="Vector2"/>.</param>
    /// <returns><c>true</c> if <see cref="Vector2"/> is inside <see cref="RectangleF"/>, otherwise <c>false</c>.</returns>
    public bool Contains(Vector2 vector2D) => Contains(vector2D.X, vector2D.Y);

    /// <summary>
    /// Checks, if specified <see cref="Int2"/> is inside <see cref="RectangleF"/>.
    /// </summary>
    /// <param name="point">Coordinate <see cref="Int2"/>.</param>
    /// <returns><c>true</c> if <see cref="Int2"/> is inside <see cref="RectangleF"/>, otherwise <c>false</c>.</returns>
    public bool Contains(Int2 point) => Contains(point.X, point.Y);

    /// <summary>Determines whether a specified rectangle intersects with this rectangle.</summary>
    /// <param name="value">The rectangle to evaluate.</param>
    public readonly bool Intersects(RectangleF value)
    {
        Intersects(in value, out var result);
        return result;
    }

    /// <summary>
    /// Determines whether a specified rectangle intersects with this rectangle.
    /// </summary>
    /// <param name="value">The rectangle to evaluate</param>
    /// <param name="result">[OutAttribute] true if the specified rectangle intersects with this one; false otherwise.</param>
    public readonly void Intersects(in RectangleF value, out bool result) => result = (value.X < Right) && (X < value.Right) && (value.Y < Bottom) && (Y < value.Bottom);

    /// <summary>
    /// Creates a rectangle defining the area where one rectangle overlaps with another rectangle.
    /// </summary>
    /// <param name="value1">The first Rectangle to compare.</param>
    /// <param name="value2">The second Rectangle to compare.</param>
    /// <returns>The intersection rectangle.</returns>
    public static RectangleF Intersect(RectangleF value1, RectangleF value2)
    {
        Intersect(in value1, in value2, out var result);
        return result;
    }

    /// <summary>Creates a rectangle defining the area where one rectangle overlaps with another rectangle.</summary>
    /// <param name="value1">The first rectangle to compare.</param>
    /// <param name="value2">The second rectangle to compare.</param>
    /// <param name="result">[OutAttribute] The area where the two first parameters overlap.</param>
    public static void Intersect(in RectangleF value1, in RectangleF value2, out RectangleF result)
    {
        float newLeft = (value1.X > value2.X) ? value1.X : value2.X;
        float newTop = (value1.Y > value2.Y) ? value1.Y : value2.Y;
        float newRight = (value1.Right < value2.Right) ? value1.Right : value2.Right;
        float newBottom = (value1.Bottom < value2.Bottom) ? value1.Bottom : value2.Bottom;
        if ((newRight > newLeft) && (newBottom > newTop))
        {
            result = new RectangleF(newLeft, newTop, newRight - newLeft, newBottom - newTop);
        }
        else
        {
            result = Empty;
        }
    }

    /// <summary>
    /// Creates a new rectangle that exactly contains two other rectangles.
    /// </summary>
    /// <param name="value1">The first rectangle to contain.</param>
    /// <param name="value2">The second rectangle to contain.</param>
    /// <returns>The union rectangle.</returns>
    public static RectangleF Union(RectangleF value1, RectangleF value2)
    {
        Union(in value1, in value2, out var result);
        return result;
    }

    /// <summary>
    /// Creates a new rectangle that exactly contains two other rectangles.
    /// </summary>
    /// <param name="value1">The first rectangle to contain.</param>
    /// <param name="value2">The second rectangle to contain.</param>
    /// <param name="result">[OutAttribute] The rectangle that must be the union of the first two rectangles.</param>
    public static void Union(in RectangleF value1, in RectangleF value2, out RectangleF result)
    {
        var left = Math.Min(value1.Left, value2.Left);
        var right = Math.Max(value1.Right, value2.Right);
        var top = Math.Min(value1.Top, value2.Top);
        var bottom = Math.Max(value1.Bottom, value2.Bottom);
        result = new RectangleF(left, top, right - left, bottom - top);
    }

    /// <summary>
    /// Determines whether the specified <see cref="object"/> is equal to this instance.
    /// </summary>
    /// <param name="obj">The <see cref="object"/> to compare with this instance.</param>
    /// <returns>
    /// <c>true</c> if the specified <see cref="object"/> is equal to this instance; otherwise, <c>false</c>.
    /// </returns>
    public readonly override bool Equals(object? obj) => obj is RectangleF other && Equals(other);

    /// <inheritdoc/>
    public readonly bool Equals(RectangleF other) =>
        MathUtil.Equals(other.Left, Left) &&
        MathUtil.Equals(other.Right, Right) &&
        MathUtil.Equals(other.Top, Top) &&
        MathUtil.Equals(other.Bottom, Bottom);

    /// <summary>
    /// Returns a hash code for this instance.
    /// </summary>
    /// <returns>
    /// A hash code for this instance, suitable for use in hashing algorithms and data structures like a hash table.
    /// </returns>
    public readonly override int GetHashCode()
    {
        unchecked
        {
            int result = X.GetHashCode();
            result = (result * 397) ^ Y.GetHashCode();
            result = (result * 397) ^ Width.GetHashCode();
            result = (result * 397) ^ Height.GetHashCode();
            return result;
        }
    }

    /// <summary>
    /// Implements the operator ==.
    /// </summary>
    /// <param name="left">The left.</param>
    /// <param name="right">The right.</param>
    /// <returns>The result of the operator.</returns>
    public static bool operator ==(RectangleF left, RectangleF right) => left.Equals(right);

    /// <summary>
    /// Implements the operator !=.
    /// </summary>
    /// <param name="left">The left.</param>
    /// <param name="right">The right.</param>
    /// <returns>The result of the operator.</returns>
    public static bool operator !=(RectangleF left, RectangleF right) => !(left == right);

    /// <summary>
    /// Performs an explicit conversion to <see cref="Rectangle"/> structure.
    /// </summary>
    /// <remarks>Performs direct float to int conversion, any fractional data is truncated.</remarks>
    /// <param name="value">The source <see cref="RectangleF"/> value.</param>
    /// <returns>A converted <see cref="Rectangle"/> structure.</returns>
    public static explicit operator Rectangle(RectangleF value) => 
        new((int)value.X, (int)value.Y, (int)value.Width, (int)value.Height);

    /// <inheritdoc/>
    public readonly override string ToString() => 
        string.Format(CultureInfo.CurrentCulture, "X:{0} Y:{1} Width:{2} Height:{3}", X, Y, Width, Height);
}