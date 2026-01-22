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
/// A bounding frustum.
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct BoundingFrustum
{
    /// <summary>
    /// The left plane of this frustum.
    /// </summary>
    public Plane Left;

    /// <summary>
    /// The right plane of this frustum.
    /// </summary>
    public Plane Right;

    /// <summary>
    /// The top  plane of this frustum.
    /// </summary>
    public Plane Top;

    /// <summary>
    /// The bottom plane of this frustum.
    /// </summary>
    public Plane Bottom;

    /// <summary>
    /// The near plane of this frustum.
    /// </summary>
    public Plane Near;

    /// <summary>
    /// The far plane of this frustum.
    /// </summary>
    public Plane Far;

    /// <summary>
    /// Initializes a new instance of the <see cref="BoundingFrustum"/> struct from a matrix view-projection.
    /// </summary>
    /// <param name="matrix">The matrix view projection.</param>
    public BoundingFrustum(in Matrix4 matrix)
    {
        // Left
        Plane.Normalize(
            matrix.M14 + matrix.M11,
            matrix.M24 + matrix.M21,
            matrix.M34 + matrix.M31,
            matrix.M44 + matrix.M41,
            out Left);

        // Right
        Plane.Normalize(
            matrix.M14 - matrix.M11,
            matrix.M24 - matrix.M21,
            matrix.M34 - matrix.M31,
            matrix.M44 - matrix.M41,
            out Right);

        // Top
        Plane.Normalize(
            matrix.M14 - matrix.M12,
            matrix.M24 - matrix.M22,
            matrix.M34 - matrix.M32,
            matrix.M44 - matrix.M42,
            out Top);

        // Bottom
        Plane.Normalize(
            matrix.M14 + matrix.M12,
            matrix.M24 + matrix.M22,
            matrix.M34 + matrix.M32,
            matrix.M44 + matrix.M42,
            out Bottom);

        // Near
        Plane.Normalize(
            matrix.M13,
            matrix.M23,
            matrix.M33,
            matrix.M43,
            out Near);

        // Far
        Plane.Normalize(
            matrix.M14 - matrix.M13,
            matrix.M24 - matrix.M23,
            matrix.M34 - matrix.M33,
            matrix.M44 - matrix.M43,
            out Far);
    }

    /// <summary>
    /// Check whether this frustum contains the specified <see cref="BoundingBoxExt"/>.
    /// </summary>
    /// <param name="boundingBoxExt">The bounding box.</param>
    /// <returns><c>true</c> if this frustum contains the specified bounding box.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Contains(in BoundingBoxExt boundingBoxExt) => CollisionHelper.FrustumContainsBox(in this, in boundingBoxExt);
}