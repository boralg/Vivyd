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

using System.Globalization;
using System.Runtime.InteropServices;

namespace Vivyd;

/// <summary>
/// Represents an axis-aligned bounding box in three dimensional space.
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct BoundingBox : IEquatable<BoundingBox>, IFormattable, IIntersectableWithRay, IIntersectableWithPlane
{
    /// <summary>
    /// A <see cref="BoundingBox"/> which represents an empty space.
    /// </summary>
    public static readonly BoundingBox Empty = new(new Vector3(float.MaxValue), new Vector3(float.MinValue));

    /// <summary>
    /// The minimum point of the box.
    /// </summary>
    public Vector3 Min;

    /// <summary>
    /// The maximum point of the box.
    /// </summary>
    public Vector3 Max;

    /// <summary>
    /// Initializes a new instance of the <see cref="BoundingBox"/> struct.
    /// </summary>
    /// <param name="min">The minimum vertex of the bounding box.</param>
    /// <param name="max">The maximum vertex of the bounding box.</param>
    public BoundingBox(Vector3 min, Vector3 max)
    {
        Min = min;
        Max = max;
    }

    /// <summary>
    /// Gets the center of this bouding box.
    /// </summary>
    public readonly Vector3 Center => (Min + Max) / 2;

    /// <summary>
    /// Gets the extent of this bouding box.
    /// </summary>
    public readonly Vector3 Extent => (Max - Min) / 2;

    /// <summary>
    /// Retrieves the eight corners of the bounding box.
    /// </summary>
    /// <returns>An array of points representing the eight corners of the bounding box.</returns>
    public readonly Vector3[] Corners => new Vector3[]
    {
        new(Min.X, Max.Y, Max.Z),
        new(Max.X, Max.Y, Max.Z),
        new(Max.X, Min.Y, Max.Z),
        new(Min.X, Min.Y, Max.Z),
        new(Min.X, Max.Y, Min.Z),
        new(Max.X, Max.Y, Min.Z),
        new(Max.X, Min.Y, Min.Z),
        new(Min.X, Min.Y, Min.Z)
    };

    /// <summary>
    /// Determines if there is an intersection between the current object and a <see cref="Ray"/>.
    /// </summary>
    /// <param name="ray">The ray to test.</param>
    /// <returns>Whether the two objects intersected.</returns>
    public readonly bool Intersects(in Ray ray) => CollisionHelper.RayIntersectsBox(ray, this, out float _);

    /// <summary>
    /// Determines if there is an intersection between the current object and a <see cref="Ray"/>.
    /// </summary>
    /// <param name="ray">The ray to test.</param>
    /// <param name="distance">When the method completes, contains the distance of the intersection,
    /// or 0 if there was no intersection.</param>
    /// <returns>Whether the two objects intersected.</returns>
    public readonly bool Intersects(in Ray ray, out float distance) => CollisionHelper.RayIntersectsBox(ray, this, out distance);

    /// <summary>
    /// Determines if there is an intersection between the current object and a <see cref="Ray"/>.
    /// </summary>
    /// <param name="ray">The ray to test.</param>
    /// <param name="point">When the method completes, contains the point of intersection,
    /// or <see cref="Vector3.Zero"/> if there was no intersection.</param>
    /// <returns>Whether the two objects intersected.</returns>
    public readonly bool Intersects(in Ray ray, out Vector3 point) =>
        CollisionHelper.RayIntersectsBox(ray, this, out point);

    /// <summary>
    /// Determines if there is an intersection between the current object and a <see cref="Plane"/>.
    /// </summary>
    /// <param name="plane">The plane to test.</param>
    /// <returns>Whether the two objects intersected.</returns>
    public readonly PlaneIntersectionType Intersects(in Plane plane) => CollisionHelper.PlaneIntersectsBox(plane, this);

    /// <summary>
    /// Determines if there is an intersection between the current object and a triangle.
    /// </summary>
    /// <param name="vertex1">The first vertex of the triangle to test.</param>
    /// <param name="vertex2">The second vertex of the triagnle to test.</param>
    /// <param name="vertex3">The third vertex of the triangle to test.</param>
    /// <returns>Whether the two objects intersected.</returns>
    public readonly bool Intersects(in Vector3 vertex1, in Vector3 vertex2, in Vector3 vertex3) =>
        CollisionHelper.BoxIntersectsTriangle(this, vertex1, vertex2, vertex3);


    /// <summary>
    /// Determines if there is an intersection between the current object and a <see cref="BoundingBox"/>.
    /// </summary>
    /// <param name="box">The box to test.</param>
    /// <returns>Whether the two objects intersected.</returns>
    public readonly bool Intersects(in BoundingBox box) => CollisionHelper.BoxIntersectsBox(this, box);

    /// <summary>
    /// Determines if there is an intersection between the current object and a <see cref="BoundingSphere"/>.
    /// </summary>
    /// <param name="sphere">The sphere to test.</param>
    /// <returns>Whether the two objects intersected.</returns>
    public readonly bool Intersects(in BoundingSphere sphere) => CollisionHelper.BoxIntersectsSphere(this, sphere);

    /// <summary>
    /// Determines whether the current objects contains a point.
    /// </summary>
    /// <param name="point">The point to test.</param>
    /// <returns>The type of containment the two objects have.</returns>
    public readonly ContainmentType Contains(in Vector3 point) => CollisionHelper.BoxContainsPoint(this, point);

    //TODO
    /// <summary>
    /// Determines whether the current objects contains a triangle.
    /// </summary>
    /// <param name="vertex1">The first vertex of the triangle to test.</param>
    /// <param name="vertex2">The second vertex of the triangle to test.</param>
    /// <param name="vertex3">The third vertex of the triangle to test.</param>
    /// <returns>The type of containment the two objects have.</returns>
    public readonly ContainmentType Contains(in Vector3 vertex1, in Vector3 vertex2, in Vector3 vertex3) => throw new NotImplementedException();

    //return CollisionHelper.BoxContainsTriangle(this, vertex1, vertex2, vertex3);
    /// <summary>
    /// Determines whether the current objects contains a <see cref="BoundingBox"/>.
    /// </summary>
    /// <param name="box">The box to test.</param>
    /// <returns>The type of containment the two objects have.</returns>
    public readonly ContainmentType Contains(in BoundingBox box) => CollisionHelper.BoxContainsBox(this, box);

    /// <summary>
    /// Determines whether the current objects contains a <see cref="BoundingSphere"/>.
    /// </summary>
    /// <param name="sphere">The sphere to test.</param>
    /// <returns>The type of containment the two objects have.</returns>
    public readonly ContainmentType Contains(in BoundingSphere sphere) => CollisionHelper.BoxContainsSphere(this, sphere);

    /// <summary>
    /// Constructs a <see cref="BoundingBox"/> that fully contains the given points.
    /// </summary>
    /// <param name="points">The points that will be contained by the box.</param>
    /// <param name="result">When the method completes, contains the newly constructed bounding box.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="points"/> is <c>null</c>.</exception>
    public static void FromPoints(Vector3[] points, out BoundingBox result)
    {
        if (points == null)
            throw new ArgumentNullException(nameof(points));

        Vector3 min = new Vector3(float.MaxValue);
        Vector3 max = new Vector3(float.MinValue);

        foreach (var point in points)
        {
            Vector3.Min(min, point, out min);
            Vector3.Max(max, point, out max);
        }

        result = new BoundingBox(min, max);
    }

    /// <summary>
    /// Constructs a <see cref="BoundingBox"/> that fully contains the given points.
    /// </summary>
    /// <param name="points">The points that will be contained by the box.</param>
    /// <returns>The newly constructed bounding box.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="points"/> is <c>null</c>.</exception>
    public static BoundingBox FromPoints(Vector3[] points)
    {
        FromPoints(points, out var result);
        return result;
    }

    /// <summary>
    /// Constructs a <see cref="BoundingBox"/> from a given sphere.
    /// </summary>
    /// <param name="sphere">The sphere that will designate the extents of the box.</param>
    /// <param name="result">When the method completes, contains the newly constructed bounding box.</param>
    public static void FromSphere(in BoundingSphere sphere, out BoundingBox result)
    {
        result.Min = new Vector3(sphere.Center.X - sphere.Radius, sphere.Center.Y - sphere.Radius, sphere.Center.Z - sphere.Radius);
        result.Max = new Vector3(sphere.Center.X + sphere.Radius, sphere.Center.Y + sphere.Radius, sphere.Center.Z + sphere.Radius);
    }

    /// <summary>
    /// Constructs a <see cref="BoundingBox"/> from a given sphere.
    /// </summary>
    /// <param name="sphere">The sphere that will designate the extents of the box.</param>
    /// <returns>The newly constructed bounding box.</returns>
    public static BoundingBox FromSphere(in BoundingSphere sphere)
    {
        BoundingBox box;
        box.Min = new Vector3(sphere.Center.X - sphere.Radius, sphere.Center.Y - sphere.Radius, sphere.Center.Z - sphere.Radius);
        box.Max = new Vector3(sphere.Center.X + sphere.Radius, sphere.Center.Y + sphere.Radius, sphere.Center.Z + sphere.Radius);
        return box;
    }

    /// <summary>
    /// Transform a bounding box.
    /// </summary>
    /// <param name="value">The original bounding box.</param>
    /// <param name="transform">The transform to apply to the bounding box.</param>
    /// <param name="result">The transformed bounding box.</param>
    public static void Transform(in BoundingBox value, in Matrix4 transform, out BoundingBox result)
    {
        var boundingBox = new BoundingBoxExt(value);
        boundingBox.Transform(transform);
        result = (BoundingBox)boundingBox;
    }

    /// <summary>
    /// Constructs a <see cref="BoundingBox"/> that is as large enough to contains the bounding box and the given point.
    /// </summary>
    /// <param name="value1">The box to merge.</param>
    /// <param name="value2">The point to merge.</param>
    /// <param name="result">When the method completes, contains the newly constructed bounding box.</param>
    public static void Merge(in BoundingBox value1, in Vector3 value2, out BoundingBox result)
    {
        Vector3.Min(value1.Min, value2, out result.Min);
        Vector3.Max(value1.Max, value2, out result.Max);
    }
        
    /// <summary>
    /// Constructs a <see cref="BoundingBox"/> that is as large as the total combined area of the two specified boxes.
    /// </summary>
    /// <param name="value1">The first box to merge.</param>
    /// <param name="value2">The second box to merge.</param>
    /// <param name="result">When the method completes, contains the newly constructed bounding box.</param>
    public static void Merge(in BoundingBox value1, in BoundingBox value2, out BoundingBox result)
    {
        Vector3.Min(value1.Min, value2.Min, out result.Min);
        Vector3.Max(value1.Max, value2.Max, out result.Max);
    }

    /// <summary>
    /// Constructs a <see cref="BoundingBox"/> that is as large as the total combined area of the two specified boxes.
    /// </summary>
    /// <param name="value1">The first box to merge.</param>
    /// <param name="value2">The second box to merge.</param>
    /// <returns>The newly constructed bounding box.</returns>
    public static BoundingBox Merge(in BoundingBox value1, in BoundingBox value2)
    {
        BoundingBox box;
        Vector3.Min(value1.Min, value2.Min, out box.Min);
        Vector3.Max(value1.Max, value2.Max, out box.Max);
        return box;
    }

    /// <summary>
    /// Tests for equality between two objects.
    /// </summary>
    /// <param name="left">The first value to compare.</param>
    /// <param name="right">The second value to compare.</param>
    /// <returns><c>true</c> if <paramref name="left"/> has the same value as <paramref name="right"/>; otherwise, <c>false</c>.</returns>
    public static bool operator ==(BoundingBox left, BoundingBox right) => left.Equals(right);

    /// <summary>
    /// Tests for inequality between two objects.
    /// </summary>
    /// <param name="left">The first value to compare.</param>
    /// <param name="right">The second value to compare.</param>
    /// <returns><c>true</c> if <paramref name="left"/> has a different value than <paramref name="right"/>; otherwise, <c>false</c>.</returns>
    public static bool operator !=(BoundingBox left, BoundingBox right) => !left.Equals(right);

    /// <summary>
    /// Returns a <see cref="string"/> that represents this instance.
    /// </summary>
    /// <returns>
    /// A <see cref="string"/> that represents this instance.
    /// </returns>
    public readonly override string ToString() => string.Format(CultureInfo.CurrentCulture, "Minimum:{0} Maximum:{1}", Min.ToString(), Max.ToString());

    /// <summary>
    /// Returns a <see cref="string"/> that represents this instance.
    /// </summary>
    /// <param name="format">The format.</param>
    /// <returns>
    /// A <see cref="string"/> that represents this instance.
    /// </returns>
    public readonly string ToString(string? format)
    {
        if (format == null)
            return ToString();

        return string.Format(CultureInfo.CurrentCulture, "Minimum:{0} Maximum:{1}", Min.ToString(format, CultureInfo.CurrentCulture),
            Max.ToString(format, CultureInfo.CurrentCulture));
    }

    /// <summary>
    /// Returns a <see cref="string"/> that represents this instance.
    /// </summary>
    /// <param name="formatProvider">The format provider.</param>
    /// <returns>
    /// A <see cref="string"/> that represents this instance.
    /// </returns>
    public readonly string ToString(IFormatProvider? formatProvider) => string.Format(formatProvider, "Minimum:{0} Maximum:{1}", Min.ToString(), Max.ToString());

    /// <summary>
    /// Returns a <see cref="string"/> that represents this instance.
    /// </summary>
    /// <param name="format">The format.</param>
    /// <param name="formatProvider">The format provider.</param>
    /// <returns>
    /// A <see cref="string"/> that represents this instance.
    /// </returns>
    public readonly string ToString(string? format, IFormatProvider? formatProvider)
    {
        if (format == null)
            return ToString(formatProvider);

        return string.Format(formatProvider, "Minimum:{0} Maximum:{1}", Min.ToString(format, formatProvider),
            Max.ToString(format, formatProvider));
    }

    /// <summary>
    /// Returns a hash code for this instance.
    /// </summary>
    /// <returns>
    /// A hash code for this instance, suitable for use in hashing algorithms and data structures like a hash table. 
    /// </returns>
    public readonly override int GetHashCode() => Min.GetHashCode() + Max.GetHashCode();

    /// <summary>
    /// Determines whether the specified <see cref="Vector4"/> is equal to this instance.
    /// </summary>
    /// <param name="value">The <see cref="Vector4"/> to compare with this instance.</param>
    /// <returns>
    /// <c>true</c> if the specified <see cref="Vector4"/> is equal to this instance; otherwise, <c>false</c>.
    /// </returns>
    public readonly bool Equals(BoundingBox value) => Min == value.Min && Max == value.Max;

    /// <summary>
    /// Determines whether the specified <see cref="object"/> is equal to this instance.
    /// </summary>
    /// <param name="value">The <see cref="object"/> to compare with this instance.</param>
    /// <returns>
    /// <c>true</c> if the specified <see cref="object"/> is equal to this instance; otherwise, <c>false</c>.
    /// </returns>
    public readonly override bool Equals(object? value) => value is BoundingBox box && Equals(box);
}