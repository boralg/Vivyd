// Copyright (c) 2026 boralg
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.
//
// -----------------------------------------------------------------------------------
// This code is based on the Stride.Core.Mathematics project.
// https://github.com/stride3d/stride/tree/master/sources/core/Stride.Core.Mathematics
// -----------------------------------------------------------------------------------
//
// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Vivyd;

/// <summary>
/// Represents an axis-aligned bounding box in three dimensional space that store only the Center and Extent.
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct BoundingBoxExt : IEquatable<BoundingBoxExt>
{
    /// <summary>
    /// A <see cref="BoundingBoxExt"/> which represents an empty space.
    /// </summary>
    public static readonly BoundingBoxExt Empty = new(BoundingBox.Empty);

    /// <summary>
    /// The center of this bounding box.
    /// </summary>
    public Vector3 Center;

    /// <summary>
    /// The extent of this bounding box.
    /// </summary>
    public Vector3 Extent;

    /// <summary>
    /// Initializes a new instance of the <see cref="Vivyd.BoundingBoxExt" /> struct.
    /// </summary>
    /// <param name="box">The box.</param>
    public BoundingBoxExt(BoundingBox box)
    {
        Center = box.Center;
        Extent = box.Extent;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Vivyd.BoundingBoxExt"/> struct.
    /// </summary>
    /// <param name="minimum">The minimum vertex of the bounding box.</param>
    /// <param name="maximum">The maximum vertex of the bounding box.</param>
    public BoundingBoxExt(Vector3 minimum, Vector3 maximum)
    {
        Center = (minimum + maximum) / 2;
        Extent = (maximum - minimum) / 2;
    }

    /// <summary>
    /// Gets the minimum.
    /// </summary>
    /// <value>The minimum.</value>
    public readonly Vector3 Minimum => Center - Extent;

    /// <summary>
    /// Gets the maximum.
    /// </summary>
    /// <value>The maximum.</value>
    public readonly Vector3 Maximum => Center + Extent;

    /// <summary>
    /// Transform this Bounding box
    /// </summary>
    /// <param name="world">The transform to apply to the bounding box.</param>
    public void Transform(Matrix4 world)
    {
        // http://zeuxcg.org/2010/10/17/aabb-from-obb-with-component-wise-abs/
        // Compute transformed AABB (by world)
        var center = Center;
        var extent = Extent;

        Vector3.TransformCoordinate(in center, in world, out Center);
        
        // Update world matrix into absolute form
        var worldCopy = world;
        var matrixData = MemUtil.AsFloatSpan(ref worldCopy);
        for (int j = 0; j < 16; j++)
            matrixData[j] = MathF.Abs(matrixData[j]);

        Vector3.TransformNormal(extent, worldCopy, out Extent);
    }

    /// <summary>
    /// Constructs a <see cref="Vivyd.BoundingBoxExt"/> that is as large as the total combined area of the two specified boxes.
    /// </summary>
    /// <param name="value1">The first box to merge.</param>
    /// <param name="value2">The second box to merge.</param>
    /// <param name="result">When the method completes, contains the newly constructed bounding box.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Merge(in BoundingBoxExt value1, in BoundingBoxExt value2, out BoundingBoxExt result)
    {
        var maximum = Vector3.Max(value1.Maximum, value2.Maximum);
        var minimum = Vector3.Min(value1.Minimum, value2.Minimum);

        result.Center = (minimum + maximum) / 2;
        result.Extent = (maximum - minimum) / 2;
    }

    /// <inheritdoc/>
    public readonly bool Equals(BoundingBoxExt other) => Center.Equals(other.Center) && Extent.Equals(other.Extent);

    /// <inheritdoc/>
    public readonly override bool Equals(object? obj) => obj is BoundingBoxExt ext && Equals(ext);

    /// <inheritdoc/>
    public readonly override int GetHashCode() => unchecked(Center.GetHashCode() * 397 ^ Extent.GetHashCode());

    /// <summary>
    /// Tests for equality between two objects.
    /// </summary>
    /// <param name="left">The first value to compare.</param>
    /// <param name="right">The second value to compare.</param>
    /// <returns><c>true</c> if <paramref name="left"/> has the same value as <paramref name="right"/>; otherwise, <c>false</c>.</returns>
    public static bool operator ==(BoundingBoxExt left, BoundingBoxExt right) => left.Equals(right);

    /// <summary>
    /// Tests for inequality between two objects.
    /// </summary>
    /// <param name="left">The first value to compare.</param>
    /// <param name="right">The second value to compare.</param>
    /// <returns><c>true</c> if <paramref name="left"/> has a different value than <paramref name="right"/>; otherwise, <c>false</c>.</returns>
    public static bool operator !=(BoundingBoxExt left, BoundingBoxExt right) => !left.Equals(right);

    /// <summary>
    /// Performs an explicit conversion from <see cref="BoundingBoxExt"/> to <see cref="BoundingBox"/>.
    /// </summary>
    /// <param name="bbExt">The bb ext.</param>
    /// <returns>The result of the conversion.</returns>
    public static explicit operator BoundingBox(BoundingBoxExt bbExt) => new(bbExt.Minimum, bbExt.Maximum);

    /// <summary>
    /// Performs an explicit conversion from <see cref="BoundingBox"/> to <see cref="BoundingBoxExt"/>.
    /// </summary>
    /// <param name="boundingBox">The bounding box.</param>
    /// <returns>The result of the conversion.</returns>
    public static explicit operator BoundingBoxExt(BoundingBox boundingBox) => new(boundingBox);
}