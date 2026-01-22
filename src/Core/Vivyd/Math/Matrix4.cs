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
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using MatrixDotnet = System.Numerics.Matrix4x4;

namespace Vivyd;

/// <summary>
/// Represents a 4x4 mathematical matrix.
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct Matrix4 : IEquatable<Matrix4>, IFormattable
{
    /// <summary> Are matrices row or column major </summary>
    /// <remarks>
    /// .NET's <see cref="System.Numerics.Matrix4x4"/> is row major.
    /// </remarks>
    public const bool LayoutIsRowMajor = false;

    /// <summary>
    /// A <see cref="Matrix4"/> with all of its components set to zero.
    /// </summary>
    public static readonly Matrix4 Zero;

    /// <summary>
    /// The identity <see cref="Matrix4"/>.
    /// </summary>
    public static readonly Matrix4 Identity = new() { M11 = 1.0f, M22 = 1.0f, M33 = 1.0f, M44 = 1.0f };

    /// <summary>
    /// Value at row 1 column 1 of the matrix.
    /// </summary>
    public float M11;

    /// <summary>
    /// Value at row 2 column 1 of the matrix.
    /// </summary>
    public float M21;

    /// <summary>
    /// Value at row 3 column 1 of the matrix.
    /// </summary>
    public float M31;

    /// <summary>
    /// Value at row 4 column 1 of the matrix.
    /// </summary>
    public float M41;

    /// <summary>
    /// Value at row 1 column 2 of the matrix.
    /// </summary>
    public float M12;

    /// <summary>
    /// Value at row 2 column 2 of the matrix.
    /// </summary>
    public float M22;

    /// <summary>
    /// Value at row 3 column 2 of the matrix.
    /// </summary>
    public float M32;

    /// <summary>
    /// Value at row 4 column 2 of the matrix.
    /// </summary>
    public float M42;

    /// <summary>
    /// Value at row 1 column 3 of the matrix.
    /// </summary>
    public float M13;

    /// <summary>
    /// Value at row 2 column 3 of the matrix.
    /// </summary>
    public float M23;

    /// <summary>
    /// Value at row 3 column 3 of the matrix.
    /// </summary>
    public float M33;

    /// <summary>
    /// Value at row 4 column 3 of the matrix.
    /// </summary>
    public float M43;

    /// <summary>
    /// Value at row 1 column 4 of the matrix.
    /// </summary>
    public float M14;

    /// <summary>
    /// Value at row 2 column 4 of the matrix.
    /// </summary>
    public float M24;

    /// <summary>
    /// Value at row 3 column 4 of the matrix.
    /// </summary>
    public float M34;

    /// <summary>
    /// Value at row 4 column 4 of the matrix.
    /// </summary>
    public float M44;

    /// <summary>
    /// Initializes a new instance of the <see cref="Matrix4"/> struct.
    /// </summary>
    /// <param name="value">The value that will be assigned to all components.</param>
    public Matrix4(float value)
    {
        M11 = M21 = M31 = M41 =
            M12 = M22 = M32 = M42 =
                M13 = M23 = M33 = M43 =
                    M14 = M24 = M34 = M44 = value;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Matrix4"/> struct.
    /// </summary>
    /// <param name="M11">The value to assign at row 1 column 1 of the matrix.</param>
    /// <param name="M12">The value to assign at row 1 column 2 of the matrix.</param>
    /// <param name="M13">The value to assign at row 1 column 3 of the matrix.</param>
    /// <param name="M14">The value to assign at row 1 column 4 of the matrix.</param>
    /// <param name="M21">The value to assign at row 2 column 1 of the matrix.</param>
    /// <param name="M22">The value to assign at row 2 column 2 of the matrix.</param>
    /// <param name="M23">The value to assign at row 2 column 3 of the matrix.</param>
    /// <param name="M24">The value to assign at row 2 column 4 of the matrix.</param>
    /// <param name="M31">The value to assign at row 3 column 1 of the matrix.</param>
    /// <param name="M32">The value to assign at row 3 column 2 of the matrix.</param>
    /// <param name="M33">The value to assign at row 3 column 3 of the matrix.</param>
    /// <param name="M34">The value to assign at row 3 column 4 of the matrix.</param>
    /// <param name="M41">The value to assign at row 4 column 1 of the matrix.</param>
    /// <param name="M42">The value to assign at row 4 column 2 of the matrix.</param>
    /// <param name="M43">The value to assign at row 4 column 3 of the matrix.</param>
    /// <param name="M44">The value to assign at row 4 column 4 of the matrix.</param>
    public Matrix4(float M11, float M12, float M13, float M14,
        float M21, float M22, float M23, float M24,
        float M31, float M32, float M33, float M34,
        float M41, float M42, float M43, float M44)
    {
        this.M11 = M11; this.M12 = M12; this.M13 = M13; this.M14 = M14;
        this.M21 = M21; this.M22 = M22; this.M23 = M23; this.M24 = M24;
        this.M31 = M31; this.M32 = M32; this.M33 = M33; this.M34 = M34;
        this.M41 = M41; this.M42 = M42; this.M43 = M43; this.M44 = M44;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Matrix4"/> struct.
    /// </summary>
    /// <param name="values">The values to assign to the components of the matrix. This must be an array with exactly 16 elements.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="values"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="values"/> contains more or less than sixteen elements.</exception>
    public Matrix4(float[] values) : this((Span<float>)values)
    { }

    /// <summary>
    /// Initializes a new instance of the <see cref="Matrix4"/> struct.
    /// </summary>
    /// <param name="values">The values to assign to the components of the matrix. This must be a span with exactly 16 elements.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="values"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="values"/> contains more or less than 16 elements.</exception>
    public Matrix4(Span<float> values)
    {
        if (values == null)
            throw new ArgumentNullException(nameof(values));
        if (values.Length != 16)
            throw new ArgumentOutOfRangeException(nameof(values), "There must be exactly 16 input values for Matrix.");

        M11 = values[0];
        M12 = values[1];
        M13 = values[2];
        M14 = values[3];

        M21 = values[4];
        M22 = values[5];
        M23 = values[6];
        M24 = values[7];

        M31 = values[8];
        M32 = values[9];
        M33 = values[10];
        M34 = values[11];

        M41 = values[12];
        M42 = values[13];
        M43 = values[14];
        M44 = values[15];
    }

    /// <summary>
    /// Gets or sets the first row in the matrix; that is M11, M12, M13, and M14.
    /// </summary>
    public Vector4 Row1
    {
        readonly get => new(M11, M12, M13, M14);
        set { M11 = value.X; M12 = value.Y; M13 = value.Z; M14 = value.W; }
    }

    /// <summary>
    /// Gets or sets the second row in the matrix; that is M21, M22, M23, and M24.
    /// </summary>
    public Vector4 Row2
    {
        readonly get => new(M21, M22, M23, M24);
        set { M21 = value.X; M22 = value.Y; M23 = value.Z; M24 = value.W; }
    }

    /// <summary>
    /// Gets or sets the third row in the matrix; that is M31, M32, M33, and M34.
    /// </summary>
    public Vector4 Row3
    {
        readonly get => new(M31, M32, M33, M34);
        set { M31 = value.X; M32 = value.Y; M33 = value.Z; M34 = value.W; }
    }

    /// <summary>
    /// Gets or sets the fourth row in the matrix; that is M41, M42, M43, and M44.
    /// </summary>
    public Vector4 Row4
    {
        readonly get => new(M41, M42, M43, M44);
        set { M41 = value.X; M42 = value.Y; M43 = value.Z; M44 = value.W; }
    }

    /// <summary>
    /// Gets or sets the first column in the matrix; that is M11, M21, M31, and M41.
    /// </summary>
    public Vector4 Column1
    {
        readonly get => new(M11, M21, M31, M41);
        set { M11 = value.X; M21 = value.Y; M31 = value.Z; M41 = value.W; }
    }

    /// <summary>
    /// Gets or sets the second column in the matrix; that is M12, M22, M32, and M42.
    /// </summary>
    public Vector4 Column2
    {
        readonly get => new(M12, M22, M32, M42);
        set { M12 = value.X; M22 = value.Y; M32 = value.Z; M42 = value.W; }
    }

    /// <summary>
    /// Gets or sets the third column in the matrix; that is M13, M23, M33, and M43.
    /// </summary>
    public Vector4 Column3
    {
        readonly get => new(M13, M23, M33, M43);
        set { M13 = value.X; M23 = value.Y; M33 = value.Z; M43 = value.W; }
    }

    /// <summary>
    /// Gets or sets the fourth column in the matrix; that is M14, M24, M34, and M44.
    /// </summary>
    public Vector4 Column4
    {
        readonly get => new(M14, M24, M34, M44);
        set { M14 = value.X; M24 = value.Y; M34 = value.Z; M44 = value.W; }
    }

    /// <summary>
    /// Gets or sets the translation of the matrix; that is M41, M42, and M43.
    /// </summary>
    public Vector3 TranslationVector
    {
        readonly get => new(M14, M24, M34);
        set { M14 = value.X; M24 = value.Y; M34 = value.Z; }
    }

    /// <summary>
    /// Gets or sets the scale of the matrix; that is M11, M22, and M33.
    /// </summary>
    /// <remarks>This property does not do any computation and will return a correct scale vector only if the matrix is a scale matrix.</remarks>
    public Vector3 ScaleVector
    {
        readonly get => new(M11, M22, M33);
        set { M11 = value.X; M22 = value.Y; M33 = value.Z; }
    }

    /// <summary>
    /// Gets or sets the up <see cref="Vector3"/> of the matrix; that is M21, M22, and M23.
    /// </summary>
    public Vector3 Up
    {
        readonly get => new(M21, M22, M23);
        set { M21 = value.X; M22 = value.Y; M23 = value.Z; }
    }

    /// <summary>
    /// Gets or sets the down <see cref="Vector3"/> of the matrix; that is -M21, -M22, and -M23.
    /// </summary>
    public Vector3 Down
    {
        readonly get => new(-M21, -M22, -M23);
        set { M21 = -value.X; M22 = -value.Y; M23 = -value.Z; }
    }

    /// <summary>
    /// Gets or sets the right <see cref="Vector3"/> of the matrix; that is M11, M12, and M13.
    /// </summary>
    public Vector3 Right
    {
        readonly get => new(M11, M12, M13);
        set { M11 = value.X; M12 = value.Y; M13 = value.Z; }
    }

    /// <summary>
    /// Gets or sets the left <see cref="Vector3"/> of the matrix; that is -M11, -M12, and -M13.
    /// </summary>
    public Vector3 Left
    {
        readonly get => new(-M11, -M12, -M13);
        set { M11 = -value.X; M12 = -value.Y; M13 = -value.Z; }
    }

    /// <summary>
    /// Gets or sets the forward <see cref="Vector3"/> of the matrix; that is -M31, -M32, and -M33.
    /// </summary>
    public Vector3 Forward
    {
        readonly get => new(-M31, -M32, -M33);
        set { M31 = -value.X; M32 = -value.Y; M33 = -value.Z; }
    }

    /// <summary>
    /// Gets or sets the backward <see cref="Vector3"/> of the matrix; that is M31, M32, and M33.
    /// </summary>
    public Vector3 Backward
    {
        readonly get => new(M31, M32, M33);
        set { M31 = value.X; M32 = value.Y; M33 = value.Z; }
    }

    /// <summary>
    /// Gets a value indicating whether this instance is an identity matrix.
    /// </summary>
    /// <value>
    /// <c>true</c> if this instance is an identity matrix; otherwise, <c>false</c>.
    /// </value>
    public readonly bool IsIdentity => Equals(Identity);

    /// <summary>
    /// Gets or sets the component at the specified index.
    /// </summary>
    /// <value>The value of the matrix component, depending on the index.</value>
    /// <param name="index">The zero-based index of the component to access.</param>
    /// <returns>The value of the component at the specified index.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Thrown when the <paramref name="index"/> is out of the range [0, 15].</exception>
    public float this[int index]
    {
        readonly get =>
            index switch
            {
                0 => M11,
                1 => M12,
                2 => M13,
                3 => M14,
                4 => M21,
                5 => M22,
                6 => M23,
                7 => M24,
                8 => M31,
                9 => M32,
                10 => M33,
                11 => M34,
                12 => M41,
                13 => M42,
                14 => M43,
                15 => M44,
                _ => throw new ArgumentOutOfRangeException(nameof(index),
                    "Indices for Matrix run from 0 to 15, inclusive.")
            };

        set
        {
            switch (index)
            {
                case 0: M11 = value; break;
                case 1: M12 = value; break;
                case 2: M13 = value; break;
                case 3: M14 = value; break;
                case 4: M21 = value; break;
                case 5: M22 = value; break;
                case 6: M23 = value; break;
                case 7: M24 = value; break;
                case 8: M31 = value; break;
                case 9: M32 = value; break;
                case 10: M33 = value; break;
                case 11: M34 = value; break;
                case 12: M41 = value; break;
                case 13: M42 = value; break;
                case 14: M43 = value; break;
                case 15: M44 = value; break;
                default: throw new ArgumentOutOfRangeException(nameof(index), "Indices for Matrix run from 0 to 15, inclusive.");
            }
        }
    }

    /// <summary>
    /// Gets or sets the component at the specified index.
    /// </summary>
    /// <value>The value of the matrix component, depending on the index.</value>
    /// <param name="row">The row of the matrix to access.</param>
    /// <param name="column">The column of the matrix to access.</param>
    /// <returns>The value of the component at the specified index.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Thrown when the <paramref name="row"/> or <paramref name="column"/>is out of the range [0, 3].</exception>
    public float this[int row, int column]
    {
        readonly get
        {
            if (row is < 0 or > 3)
                throw new ArgumentOutOfRangeException(nameof(row), "Rows and columns for matrices run from 0 to 3, inclusive.");
            if (column is < 0 or > 3)
                throw new ArgumentOutOfRangeException(nameof(column), "Rows and columns for matrices run from 0 to 3, inclusive.");

            return this[(row * 4) + column];
        }

        set
        {
            if (row is < 0 or > 3)
                throw new ArgumentOutOfRangeException(nameof(row), "Rows and columns for matrices run from 0 to 3, inclusive.");
            if (column is < 0 or > 3)
                throw new ArgumentOutOfRangeException(nameof(column), "Rows and columns for matrices run from 0 to 3, inclusive.");

            this[(row * 4) + column] = value;
        }
    }

    /// <summary>
    /// The determinant of the matrix.
    /// </summary>
    public readonly float Determinant
    {
        get
        {
            float temp1 = (M33 * M44) - (M34 * M43);
            float temp2 = (M32 * M44) - (M34 * M42);
            float temp3 = (M32 * M43) - (M33 * M42);
            float temp4 = (M31 * M44) - (M34 * M41);
            float temp5 = (M31 * M43) - (M33 * M41);
            float temp6 = (M31 * M42) - (M32 * M41);

            return ((((M11 * (((M22 * temp1) - (M23 * temp2)) + (M24 * temp3))) - (M12 * (((M21 * temp1) -
                        (M23 * temp4)) + (M24 * temp5)))) + (M13 * (((M21 * temp2) - (M22 * temp4)) + (M24 * temp6)))) -
                    (M14 * (((M21 * temp3) - (M22 * temp5)) + (M23 * temp6))));
        }
    }

    /// <summary>
    /// Inverts the matrix.
    /// </summary>
    public void Invert()
    {
        Invert(this, out this);
    }

    /// <summary>
    /// Transposes the matrix.
    /// </summary>
    public void Transpose()
    {
        float temp;

        temp = M21; M21 = M12; M12 = temp;
        temp = M31; M31 = M13; M13 = temp;
        temp = M41; M41 = M14; M14 = temp;

        temp = M32; M32 = M23; M23 = temp;
        temp = M42; M42 = M24; M24 = temp;

        temp = M43; M43 = M34; M34 = temp;
    }

    /// <summary>
    /// Orthogonalizes the specified matrix.
    /// </summary>
    /// <remarks>
    /// <para>Orthogonalization is the process of making all rows orthogonal to each other. This
    /// means that any given row in the matrix will be orthogonal to any other given row in the
    /// matrix.</para>
    /// <para>Because this method uses the modified Gram-Schmidt process, the resulting matrix
    /// tends to be numerically unstable. The numeric stability decreases according to the rows
    /// so that the first row is the most stable and the last row is the least stable.</para>
    /// <para>This operation is performed on the rows of the matrix rather than the columns.
    /// If you wish for this operation to be performed on the columns, first transpose the
    /// input and then transpose the output.</para>
    /// </remarks>
    public void Orthogonalize()
    {
        Orthogonalize(this, out this);
    }

    /// <summary>
    /// Orthonormalizes the specified matrix.
    /// </summary>
    /// <remarks>
    /// <para>Orthonormalization is the process of making all rows and columns orthogonal to each
    /// other and making all rows and columns of unit length. This means that any given row will
    /// be orthogonal to any other given row and any given column will be orthogonal to any other
    /// given column. Any given row will not be orthogonal to any given column. Every row and every
    /// column will be of unit length.</para>
    /// <para>Because this method uses the modified Gram-Schmidt process, the resulting matrix
    /// tends to be numerically unstable. The numeric stability decreases according to the rows
    /// so that the first row is the most stable and the last row is the least stable.</para>
    /// <para>This operation is performed on the rows of the matrix rather than the columns.
    /// If you wish for this operation to be performed on the columns, first transpose the
    /// input and than transpose the output.</para>
    /// </remarks>
    public void Orthonormalize()
    {
        Orthonormalize(this, out this);
    }

    /// <summary>
    /// Decomposes a matrix into an orthonormalized matrix Q and a right triangular matrix R.
    /// </summary>
    /// <param name="Q">When the method completes, contains the orthonormalized matrix of the decomposition.</param>
    /// <param name="R">When the method completes, contains the right triangular matrix of the decomposition.</param>
    public readonly void DecomposeQR(out Matrix4 Q, out Matrix4 R)
    {
        Matrix4 temp = this;
        temp.Transpose();
        Orthonormalize(temp, out Q);
        Q.Transpose();

        R = new()
        {
            M11 = Vector4.Dot(Q.Column1, Column1),
            M12 = Vector4.Dot(Q.Column1, Column2),
            M13 = Vector4.Dot(Q.Column1, Column3),
            M14 = Vector4.Dot(Q.Column1, Column4),
            M22 = Vector4.Dot(Q.Column2, Column2),
            M23 = Vector4.Dot(Q.Column2, Column3),
            M24 = Vector4.Dot(Q.Column2, Column4),
            M33 = Vector4.Dot(Q.Column3, Column3),
            M34 = Vector4.Dot(Q.Column3, Column4),
            M44 = Vector4.Dot(Q.Column4, Column4)
        };
    }

    /// <summary>
    /// Decomposes a matrix into a lower triangular matrix L and an orthonormalized matrix Q.
    /// </summary>
    /// <param name="L">When the method completes, contains the lower triangular matrix of the decomposition.</param>
    /// <param name="Q">When the method completes, contains the orthonormalized matrix of the decomposition.</param>
    public readonly void DecomposeLQ(out Matrix4 L, out Matrix4 Q)
    {
        Orthonormalize(this, out Q);

        L = new Matrix4
        {
            M11 = Vector4.Dot(Q.Row1, Row1),
            M21 = Vector4.Dot(Q.Row1, Row2),
            M22 = Vector4.Dot(Q.Row2, Row2),
            M31 = Vector4.Dot(Q.Row1, Row3),
            M32 = Vector4.Dot(Q.Row2, Row3),
            M33 = Vector4.Dot(Q.Row3, Row3),
            M41 = Vector4.Dot(Q.Row1, Row4),
            M42 = Vector4.Dot(Q.Row2, Row4),
            M43 = Vector4.Dot(Q.Row3, Row4),
            M44 = Vector4.Dot(Q.Row4, Row4)
        };
    }

    /// <summary>
    /// Decomposes a rotation matrix into the yaw, pitch, and roll
    /// </summary>
    /// <param name="yaw">The yaw.</param>
    /// <param name="pitch">The pitch.</param>
    /// <param name="roll">The roll.</param>
    public readonly void Decompose(out float yaw, out float pitch, out float roll)
    {
        pitch = MathF.Asin(-M32);
        if (MathF.Cos(pitch) > MathUtil.ZeroTolerance)
        {
            roll = MathF.Atan2(M12, M22);
            yaw = MathF.Atan2(M31, M33);
        }
        else
        {
            roll = MathF.Atan2(-M21, M11);
            yaw = 0.0f;
        }
    }

    /// <summary>
    /// Decomposes a rotation matrix with the specified X, Y and Z euler angles.
    /// Matrix.RotationX(rotation.X) * Matrix.RotationY(rotation.Y) * Matrix.RotationZ(rotation.Z) should represent the same rotation.
    /// </summary>
    /// <param name="rotation">The vector containing the 3 rotation angles to be applied in order.</param>
    public readonly void DecomposeXYZ(out Vector3 rotation)
    {
        rotation.Y = MathF.Asin(-M13);
        if (MathF.Cos(rotation.Y) > MathUtil.ZeroTolerance)
        {
            rotation.Z = MathF.Atan2(M12, M11);
            rotation.X = MathF.Atan2(M23, M33);
        }
        else
        {
            rotation.Z = MathF.Atan2(-M21, M31);
            rotation.X = 0.0f;
        }
    }

    /// <summary>
    /// Decomposes a rotation matrix with the specified X, Y and Z euler angles.
    /// Matrix.RotationX(rotation.X) * Matrix.RotationY(rotation.Y) * Matrix.RotationZ(rotation.Z) should represent the same rotation.
    /// </summary>
    /// <returns>The vector containing the 3 rotation angles to be applied in order.</returns>
    public readonly Vector3 DecomposeXYZ()
    {
        DecomposeXYZ(out var rotation);
        return rotation;
    }

    /// <summary>
    /// Decomposes a matrix into a scale, rotation, and translation.
    /// </summary>
    /// <param name="scale">When the method completes, contains the scaling component of the decomposed matrix.</param>
    /// <param name="translation">When the method completes, contains the translation component of the decomposed matrix.</param>
    /// <returns><c>true</c> if a rotation exist for this matrix, <c>false</c> otherwise.</returns>
    /// <remarks>This method is designed to decompose an SRT transformation matrix only.</remarks>
    public readonly bool Decompose(out Vector3 scale, out Vector3 translation)
    {
        //Source: Unknown
        //References: http://www.gamedev.net/community/forums/topic.asp?topic_id=441695

        //Get the translation.
        translation.X = M41;
        translation.Y = M42;
        translation.Z = M43;

        //Scaling is the length of the rows.
        scale.X = MathF.Sqrt((M11 * M11) + (M12 * M12) + (M13 * M13));
        scale.Y = MathF.Sqrt((M21 * M21) + (M22 * M22) + (M23 * M23));
        scale.Z = MathF.Sqrt((M31 * M31) + (M32 * M32) + (M33 * M33));

        //If any of the scaling factors are zero, than the rotation matrix can not exist.
        if (MathF.Abs(scale.X) < MathUtil.ZeroTolerance ||
            MathF.Abs(scale.Y) < MathUtil.ZeroTolerance ||
            MathF.Abs(scale.Z) < MathUtil.ZeroTolerance)
        {
            return false;
        }

        return true;
    }

    /// <summary>
    /// Decomposes a matrix into a scale, rotation, and translation.
    /// </summary>
    /// <param name="scale">When the method completes, contains the scaling component of the decomposed matrix.</param>
    /// <param name="rotation">When the method completes, contains the rotation component of the decomposed matrix.</param>
    /// <param name="translation">When the method completes, contains the translation component of the decomposed matrix.</param>
    /// <remarks>
    /// This method is designed to decompose an SRT transformation matrix only.
    /// </remarks>
    public readonly bool Decompose(out Vector3 scale, out Quaternion rotation, out Vector3 translation)
    {
        Decompose(out scale, out Matrix4 rotationMatrix, out translation);
        Quaternion.RotationMatrix(in rotationMatrix, out rotation);
        return true;
    }

    /// <summary>
    /// Decomposes a matrix into a scale, rotation, and translation.
    /// </summary>
    /// <param name="scale">When the method completes, contains the scaling component of the decomposed matrix.</param>
    /// <param name="rotation">When the method completes, contains the rotation component of the decomposed matrix.</param>
    /// <param name="translation">When the method completes, contains the translation component of the decomposed matrix.</param>
    /// <remarks>
    /// This method is designed to decompose an SRT transformation matrix only.
    /// </remarks>
    public readonly bool Decompose(out Vector3 scale, out Matrix4 rotation, out Vector3 translation)
    {
        //Source: Unknown
        //References: http://www.gamedev.net/community/forums/topic.asp?topic_id=441695

        //Get the translation.
        translation.X = M41;
        translation.Y = M42;
        translation.Z = M43;

        //Scaling is the length of the rows.
        scale.X = MathF.Sqrt((M11 * M11) + (M12 * M12) + (M13 * M13));
        scale.Y = MathF.Sqrt((M21 * M21) + (M22 * M22) + (M23 * M23));
        scale.Z = MathF.Sqrt((M31 * M31) + (M32 * M32) + (M33 * M33));

        //If any of the scaling factors are zero, the rotation matrix can not exist.
        if (MathF.Abs(scale.X) < MathUtil.ZeroTolerance ||
            MathF.Abs(scale.Y) < MathUtil.ZeroTolerance ||
            MathF.Abs(scale.Z) < MathUtil.ZeroTolerance)
        {
            rotation = Identity;
            return false;
        }

        // Calculate an perfect orthonormal matrix (no reflections)
        var at = new Vector3(M31 / scale.Z, M32 / scale.Z, M33 / scale.Z);
        var up = Vector3.Cross(at, new Vector3(M11 / scale.X, M12 / scale.X, M13 / scale.X));
        var right = Vector3.Cross(up, at);

        rotation = Identity;
        rotation.Right = right;
        rotation.Up = up;
        rotation.Backward = at;

        // In case of reflexions
        scale.X = Vector3.Dot(right, Right) > 0.0f ? scale.X : -scale.X;
        scale.Y = Vector3.Dot(up, Up) > 0.0f ? scale.Y : -scale.Y;
        scale.Z = Vector3.Dot(at, Backward) > 0.0f ? scale.Z : -scale.Z;

        return true;
    }

    /// <summary>
    /// Exchanges two rows in the matrix.
    /// </summary>
    /// <param name="firstRow">The first row to exchange. This is an index of the row starting at zero.</param>
    /// <param name="secondRow">The second row to exchange. This is an index of the row starting at zero.</param>
    public void ExchangeRows(int firstRow, int secondRow)
    {
        if (firstRow < 0)
            throw new ArgumentOutOfRangeException(nameof(firstRow), "The parameter firstRow must be greater than or equal to zero.");
        if (firstRow > 3)
            throw new ArgumentOutOfRangeException(nameof(firstRow), "The parameter firstRow must be less than or equal to 3.");
        if (secondRow < 0)
            throw new ArgumentOutOfRangeException(nameof(secondRow), "The parameter secondRow must be greater than or equal to zero.");
        if (secondRow > 3)
            throw new ArgumentOutOfRangeException(nameof(secondRow), "The parameter secondRow must be less than or equal to 3.");

        if (firstRow == secondRow)
            return;

        float temp0 = this[secondRow, 0];
        float temp1 = this[secondRow, 1];
        float temp2 = this[secondRow, 2];
        float temp3 = this[secondRow, 3];

        this[secondRow, 0] = this[firstRow, 0];
        this[secondRow, 1] = this[firstRow, 1];
        this[secondRow, 2] = this[firstRow, 2];
        this[secondRow, 3] = this[firstRow, 3];

        this[firstRow, 0] = temp0;
        this[firstRow, 1] = temp1;
        this[firstRow, 2] = temp2;
        this[firstRow, 3] = temp3;
    }

    /// <summary>
    /// Exchange columns.
    /// </summary>
    /// <param name="firstColumn">The first column to exchange.</param>
    /// <param name="secondColumn">The second column to exchange.</param>
    public void ExchangeColumns(int firstColumn, int secondColumn)
    {
        if (firstColumn < 0)
            throw new ArgumentOutOfRangeException(nameof(firstColumn), "The parameter firstColumn must be greater than or equal to zero.");
        if (firstColumn > 3)
            throw new ArgumentOutOfRangeException(nameof(firstColumn), "The parameter firstColumn must be less than or equal to 3.");
        if (secondColumn < 0)
            throw new ArgumentOutOfRangeException(nameof(secondColumn), "The parameter secondColumn must be greater than or equal to zero.");
        if (secondColumn > 3)
            throw new ArgumentOutOfRangeException(nameof(secondColumn), "The parameter secondColumn must be less than or equal to 3.");

        if (firstColumn == secondColumn)
            return;

        float temp0 = this[0, secondColumn];
        float temp1 = this[1, secondColumn];
        float temp2 = this[2, secondColumn];
        float temp3 = this[3, secondColumn];

        this[0, secondColumn] = this[0, firstColumn];
        this[1, secondColumn] = this[1, firstColumn];
        this[2, secondColumn] = this[2, firstColumn];
        this[3, secondColumn] = this[3, firstColumn];

        this[0, firstColumn] = temp0;
        this[1, firstColumn] = temp1;
        this[2, firstColumn] = temp2;
        this[3, firstColumn] = temp3;
    }

    /// <summary>
    /// Creates an array containing the elements of the matrix.
    /// </summary>
    /// <returns>A sixteen-element array containing the components of the matrix.</returns>
    public readonly float[] ToArray() => new[] { M11, M12, M13, M14, M21, M22, M23, M24, M31, M32, M33, M34, M41, M42, M43, M44 };

    /// <summary>
    /// Determines the sum of two matrices.
    /// </summary>
    /// <param name="left">The first matrix to add.</param>
    /// <param name="right">The second matrix to add.</param>
    /// <param name="result">When the method completes, contains the sum of the two matrices.</param>
    public static void Add(in Matrix4 left, in Matrix4 right, out Matrix4 result)
    {
        result.M11 = left.M11 + right.M11;
        result.M21 = left.M21 + right.M21;
        result.M31 = left.M31 + right.M31;
        result.M41 = left.M41 + right.M41;
        result.M12 = left.M12 + right.M12;
        result.M22 = left.M22 + right.M22;
        result.M32 = left.M32 + right.M32;
        result.M42 = left.M42 + right.M42;
        result.M13 = left.M13 + right.M13;
        result.M23 = left.M23 + right.M23;
        result.M33 = left.M33 + right.M33;
        result.M43 = left.M43 + right.M43;
        result.M14 = left.M14 + right.M14;
        result.M24 = left.M24 + right.M24;
        result.M34 = left.M34 + right.M34;
        result.M44 = left.M44 + right.M44;
    }

    /// <summary>
    /// Determines the sum of two matrices.
    /// </summary>
    /// <param name="left">The first matrix to add.</param>
    /// <param name="right">The second matrix to add.</param>
    /// <returns>The sum of the two matrices.</returns>
    public static Matrix4 Add(Matrix4 left, Matrix4 right)
    {
        Add(left, right, out var result);
        return result;
    }

    /// <summary>
    /// Determines the difference between two matrices.
    /// </summary>
    /// <param name="left">The first matrix to subtract.</param>
    /// <param name="right">The second matrix to subtract.</param>
    /// <param name="result">When the method completes, contains the difference between the two matrices.</param>
    public static void Subtract(in Matrix4 left, in Matrix4 right, out Matrix4 result)
    {
        result.M11 = left.M11 - right.M11;
        result.M21 = left.M21 - right.M21;
        result.M31 = left.M31 - right.M31;
        result.M41 = left.M41 - right.M41;
        result.M12 = left.M12 - right.M12;
        result.M22 = left.M22 - right.M22;
        result.M32 = left.M32 - right.M32;
        result.M42 = left.M42 - right.M42;
        result.M13 = left.M13 - right.M13;
        result.M23 = left.M23 - right.M23;
        result.M33 = left.M33 - right.M33;
        result.M43 = left.M43 - right.M43;
        result.M14 = left.M14 - right.M14;
        result.M24 = left.M24 - right.M24;
        result.M34 = left.M34 - right.M34;
        result.M44 = left.M44 - right.M44;
    }

    /// <summary>
    /// Determines the difference between two matrices.
    /// </summary>
    /// <param name="left">The first matrix to subtract.</param>
    /// <param name="right">The second matrix to subtract.</param>
    /// <returns>The difference between the two matrices.</returns>
    public static Matrix4 Subtract(Matrix4 left, Matrix4 right)
    {
        Subtract(left, right, out var result);
        return result;
    }

    /// <summary>
    /// Scales a matrix by the given value.
    /// </summary>
    /// <param name="left">The matrix to scale.</param>
    /// <param name="right">The amount by which to scale.</param>
    /// <param name="result">When the method completes, contains the scaled matrix.</param>
    public static void Multiply(in Matrix4 left, float right, out Matrix4 result)
    {
        result.M11 = left.M11 * right;
        result.M21 = left.M21 * right;
        result.M31 = left.M31 * right;
        result.M41 = left.M41 * right;
        result.M12 = left.M12 * right;
        result.M22 = left.M22 * right;
        result.M32 = left.M32 * right;
        result.M42 = left.M42 * right;
        result.M13 = left.M13 * right;
        result.M23 = left.M23 * right;
        result.M33 = left.M33 * right;
        result.M43 = left.M43 * right;
        result.M14 = left.M14 * right;
        result.M24 = left.M24 * right;
        result.M34 = left.M34 * right;
        result.M44 = left.M44 * right;
    }

    /// <summary>
    /// Scales a matrix by the given value.
    /// </summary>
    /// <param name="left">The matrix to scale.</param>
    /// <param name="right">The amount by which to scale.</param>
    /// <returns>The scaled matrix.</returns>
    public static Matrix4 Multiply(Matrix4 left, float right)
    {
        Multiply(left, right, out var result);
        return result;
    }

    /// <summary>
    /// Determines the product of two matrices.
    /// Variables passed as <paramref name="left"/> or <paramref name="right"/> must not be used as the out parameter
    /// <paramref name="result"/>, because <paramref name="result"/> is calculated in-place.
    /// </summary>
    /// <param name="left">The first matrix to multiply.</param>
    /// <param name="right">The second matrix to multiply.</param>
    /// <param name="result">The product of the two matrices.</param>
    public static void Multiply(in Matrix4 left, in Matrix4 right, out Matrix4 result)
    {
        ref MatrixDotnet l = ref UnsafeRefAsDotNet(in left);
        ref MatrixDotnet r = ref UnsafeRefAsDotNet(in right);
        Unsafe.SkipInit(out result);
        UnsafeRefAsDotNet(in result) = LayoutIsRowMajor ? l * r : r * l;
    }

    /// <summary>
    /// Determines the product of two matrices, equivalent to the '*' operator.
    /// </summary>
    /// <param name="left">The first matrix to multiply.</param>
    /// <param name="right">The second matrix to multiply.</param>
    /// <returns>The product of the two matrices.</returns>
    public static Matrix4 Multiply(in Matrix4 left, in Matrix4 right) => left * right;

    /// <summary>
    /// Scales a matrix by the inverse of the given value.
    /// </summary>
    /// <param name="left">The matrix to scale.</param>
    /// <param name="right">The amount by which to scale.</param>
    /// <param name="result">When the method completes, contains the scaled matrix.</param>
    public static void Divide(in Matrix4 left, float right, out Matrix4 result)
    {
        float inv = 1.0f / right;

        result.M11 = left.M11 * inv;
        result.M21 = left.M21 * inv;
        result.M31 = left.M31 * inv;
        result.M41 = left.M41 * inv;
        result.M12 = left.M12 * inv;
        result.M22 = left.M22 * inv;
        result.M32 = left.M32 * inv;
        result.M42 = left.M42 * inv;
        result.M13 = left.M13 * inv;
        result.M23 = left.M23 * inv;
        result.M33 = left.M33 * inv;
        result.M43 = left.M43 * inv;
        result.M14 = left.M14 * inv;
        result.M24 = left.M24 * inv;
        result.M34 = left.M34 * inv;
        result.M44 = left.M44 * inv;
    }

    /// <summary>
    /// Scales a matrix by the given value.
    /// </summary>
    /// <param name="left">The matrix to scale.</param>
    /// <param name="right">The amount by which to scale.</param>
    /// <returns>The scaled matrix.</returns>
    public static Matrix4 Divide(Matrix4 left, float right)
    {
        Divide(left, right, out var result);
        return result;
    }

    /// <summary>
    /// Determines the quotient of two matrices.
    /// </summary>
    /// <param name="left">The first matrix to divide.</param>
    /// <param name="right">The second matrix to divide.</param>
    /// <param name="result">When the method completes, contains the quotient of the two matrices.</param>
    public static void Divide(in Matrix4 left, in Matrix4 right, out Matrix4 result)
    {
        result.M11 = left.M11 / right.M11;
        result.M21 = left.M21 / right.M21;
        result.M31 = left.M31 / right.M31;
        result.M41 = left.M41 / right.M41;
        result.M12 = left.M12 / right.M12;
        result.M22 = left.M22 / right.M22;
        result.M32 = left.M32 / right.M32;
        result.M42 = left.M42 / right.M42;
        result.M13 = left.M13 / right.M13;
        result.M23 = left.M23 / right.M23;
        result.M33 = left.M33 / right.M33;
        result.M43 = left.M43 / right.M43;
        result.M14 = left.M14 / right.M14;
        result.M24 = left.M24 / right.M24;
        result.M34 = left.M34 / right.M34;
        result.M44 = left.M44 / right.M44;
    }

    /// <summary>
    /// Determines the quotient of two matrices.
    /// </summary>
    /// <param name="left">The first matrix to divide.</param>
    /// <param name="right">The second matrix to divide.</param>
    /// <returns>The quotient of the two matrices.</returns>
    public static Matrix4 Divide(Matrix4 left, Matrix4 right)
    {
        Divide(left, right, out var result);
        return result;
    }

    /// <summary>
    /// Performs the exponential operation on a matrix.
    /// </summary>
    /// <param name="value">The matrix to perform the operation on.</param>
    /// <param name="exponent">The exponent to raise the matrix to.</param>
    /// <param name="result">When the method completes, contains the exponential matrix.</param>
    /// <exception cref="System.ArgumentOutOfRangeException">Thrown when the <paramref name="exponent"/> is negative.</exception>
    public static void Pow(in Matrix4 value, int exponent, out Matrix4 result)
    {
        //Source: http://rosettacode.org
        //Refrence: http://rosettacode.org/wiki/Matrix-exponentiation_operator

        if (exponent < 0)
            throw new ArgumentOutOfRangeException(nameof(exponent), "The exponent can not be negative.");

        if (exponent == 0)
        {
            result = Identity;
            return;
        }

        if (exponent == 1)
        {
            result = value;
            return;
        }

        Matrix4 identity = Identity;
        Matrix4 temp = value;

        while (true)
        {
            if ((exponent & 1) != 0)
                identity = identity * temp;

            exponent /= 2;

            if (exponent > 0)
                temp *= temp;
            else
                break;
        }

        result = identity;
    }

    /// <summary>
    /// Performs the exponential operation on a matrix.
    /// </summary>
    /// <param name="value">The matrix to perform the operation on.</param>
    /// <param name="exponent">The exponent to raise the matrix to.</param>
    /// <returns>The exponential matrix.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">Thrown when the <paramref name="exponent"/> is negative.</exception>
    public static Matrix4 Pow(Matrix4 value, int exponent)
    {
        Pow(value, exponent, out var result);
        return result;
    }

    /// <summary>
    /// Negates a matrix.
    /// </summary>
    /// <param name="value">The matrix to be negated.</param>
    /// <param name="result">When the method completes, contains the negated matrix.</param>
    public static void Negate(in Matrix4 value, out Matrix4 result)
    {
        result.M11 = -value.M11;
        result.M21 = -value.M21;
        result.M31 = -value.M31;
        result.M41 = -value.M41;
        result.M12 = -value.M12;
        result.M22 = -value.M22;
        result.M32 = -value.M32;
        result.M42 = -value.M42;
        result.M13 = -value.M13;
        result.M23 = -value.M23;
        result.M33 = -value.M33;
        result.M43 = -value.M43;
        result.M14 = -value.M14;
        result.M24 = -value.M24;
        result.M34 = -value.M34;
        result.M44 = -value.M44;
    }

    /// <summary>
    /// Negates a matrix.
    /// </summary>
    /// <param name="value">The matrix to be negated.</param>
    /// <returns>The negated matrix.</returns>
    public static Matrix4 Negate(Matrix4 value)
    {
        Negate(value, out var result);
        return result;
    }

    /// <summary>
    /// Performs a linear interpolation between two matrices.
    /// </summary>
    /// <param name="start">Start matrix.</param>
    /// <param name="end">End matrix.</param>
    /// <param name="amount">Value between 0 and 1 indicating the weight of <paramref name="end"/>.</param>
    /// <param name="result">When the method completes, contains the linear interpolation of the two matrices.</param>
    /// <remarks>
    /// This method performs the linear interpolation based on the following formula.
    /// <code>start + (end - start) * amount</code>
    /// Passing <paramref name="amount"/> a value of 0 will cause <paramref name="start"/> to be returned; a value of 1 will cause <paramref name="end"/> to be returned.
    /// </remarks>
    public static void Lerp(in Matrix4 start, in Matrix4 end, float amount, out Matrix4 result)
    {
        result.M11 = start.M11 + ((end.M11 - start.M11) * amount);
        result.M21 = start.M21 + ((end.M21 - start.M21) * amount);
        result.M31 = start.M31 + ((end.M31 - start.M31) * amount);
        result.M41 = start.M41 + ((end.M41 - start.M41) * amount);
        result.M12 = start.M12 + ((end.M12 - start.M12) * amount);
        result.M22 = start.M22 + ((end.M22 - start.M22) * amount);
        result.M32 = start.M32 + ((end.M32 - start.M32) * amount);
        result.M42 = start.M42 + ((end.M42 - start.M42) * amount);
        result.M13 = start.M13 + ((end.M13 - start.M13) * amount);
        result.M23 = start.M23 + ((end.M23 - start.M23) * amount);
        result.M33 = start.M33 + ((end.M33 - start.M33) * amount);
        result.M43 = start.M43 + ((end.M43 - start.M43) * amount);
        result.M14 = start.M14 + ((end.M14 - start.M14) * amount);
        result.M24 = start.M24 + ((end.M24 - start.M24) * amount);
        result.M34 = start.M34 + ((end.M34 - start.M34) * amount);
        result.M44 = start.M44 + ((end.M44 - start.M44) * amount);
    }

    /// <summary>
    /// Performs a linear interpolation between two matrices.
    /// </summary>
    /// <param name="start">Start matrix.</param>
    /// <param name="end">End matrix.</param>
    /// <param name="amount">Value between 0 and 1 indicating the weight of <paramref name="end"/>.</param>
    /// <returns>The linear interpolation of the two matrices.</returns>
    /// <remarks>
    /// This method performs the linear interpolation based on the following formula.
    /// <code>start + (end - start) * amount</code>
    /// Passing <paramref name="amount"/> a value of 0 will cause <paramref name="start"/> to be returned; a value of 1 will cause <paramref name="end"/> to be returned.
    /// </remarks>
    public static Matrix4 Lerp(Matrix4 start, Matrix4 end, float amount)
    {
        Lerp(start, end, amount, out var result);
        return result;
    }

    /// <summary>
    /// Performs a cubic interpolation between two matrices.
    /// </summary>
    /// <param name="start">Start matrix.</param>
    /// <param name="end">End matrix.</param>
    /// <param name="amount">Value between 0 and 1 indicating the weight of <paramref name="end"/>.</param>
    /// <param name="result">When the method completes, contains the cubic interpolation of the two matrices.</param>
    public static void SmoothStep(in Matrix4 start, in Matrix4 end, float amount, out Matrix4 result)
    {
        amount = (amount > 1.0f) ? 1.0f : ((amount < 0.0f) ? 0.0f : amount);
        amount = (amount * amount) * (3.0f - (2.0f * amount));

        result.M11 = start.M11 + ((end.M11 - start.M11) * amount);
        result.M21 = start.M21 + ((end.M21 - start.M21) * amount);
        result.M31 = start.M31 + ((end.M31 - start.M31) * amount);
        result.M41 = start.M41 + ((end.M41 - start.M41) * amount);
        result.M12 = start.M12 + ((end.M12 - start.M12) * amount);
        result.M22 = start.M22 + ((end.M22 - start.M22) * amount);
        result.M32 = start.M32 + ((end.M32 - start.M32) * amount);
        result.M42 = start.M42 + ((end.M42 - start.M42) * amount);
        result.M13 = start.M13 + ((end.M13 - start.M13) * amount);
        result.M23 = start.M23 + ((end.M23 - start.M23) * amount);
        result.M33 = start.M33 + ((end.M33 - start.M33) * amount);
        result.M43 = start.M43 + ((end.M43 - start.M43) * amount);
        result.M14 = start.M14 + ((end.M14 - start.M14) * amount);
        result.M24 = start.M24 + ((end.M24 - start.M24) * amount);
        result.M34 = start.M34 + ((end.M34 - start.M34) * amount);
        result.M44 = start.M44 + ((end.M44 - start.M44) * amount);
    }

    /// <summary>
    /// Performs a cubic interpolation between two matrices.
    /// </summary>
    /// <param name="start">Start matrix.</param>
    /// <param name="end">End matrix.</param>
    /// <param name="amount">Value between 0 and 1 indicating the weight of <paramref name="end"/>.</param>
    /// <returns>The cubic interpolation of the two matrices.</returns>
    public static Matrix4 SmoothStep(Matrix4 start, Matrix4 end, float amount)
    {
        SmoothStep(start, end, amount, out var result);
        return result;
    }

    /// <summary>
    /// Calculates the transpose of the specified matrix.
    /// </summary>
    /// <param name="value">The matrix whose transpose is to be calculated.</param>
    /// <param name="result">When the method completes, contains the transpose of the specified matrix.</param>
    public static void Transpose(in Matrix4 value, out Matrix4 result)
    {
        result = new Matrix4(
            value.M11,
            value.M21,
            value.M31,
            value.M41,
            value.M12,
            value.M22,
            value.M32,
            value.M42,
            value.M13,
            value.M23,
            value.M33,
            value.M43,
            value.M14,
            value.M24,
            value.M34,
            value.M44);
    }

    /// <summary>
    /// Calculates the transpose of the specified matrix.
    /// </summary>
    /// <param name="value">The matrix whose transpose is to be calculated.</param>
    /// <returns>The transpose of the specified matrix.</returns>
    public static Matrix4 Transpose(Matrix4 value)
    {
        value.Transpose();
        return value;
    }

    /// <summary>
    /// Calculates the inverse of the specified matrix.
    /// </summary>
    /// <param name="value">The matrix whose inverse is to be calculated.</param>
    /// <param name="result">When the method completes, contains the inverse of the specified matrix.</param>
    public static void Invert(in Matrix4 value, out Matrix4 result)
    {
        // Invert works the same in row and column major, no need to transpose
        Unsafe.SkipInit(out result);
        MatrixDotnet.Invert(UnsafeRefAsDotNet(value), out UnsafeRefAsDotNet(result));
    }

    /// <summary>
    /// Calculates the inverse of the specified matrix.
    /// </summary>
    /// <param name="value">The matrix whose inverse is to be calculated.</param>
    /// <returns>The inverse of the specified matrix.</returns>
    public static Matrix4 Invert(Matrix4 value)
    {
        value.Invert();
        return value;
    }

    /// <summary>
    /// Orthogonalizes the specified matrix.
    /// </summary>
    /// <param name="value">The matrix to orthogonalize.</param>
    /// <param name="result">When the method completes, contains the orthogonalized matrix.</param>
    /// <remarks>
    /// <para>Orthogonalization is the process of making all rows orthogonal to each other. This
    /// means that any given row in the matrix will be orthogonal to any other given row in the
    /// matrix.</para>
    /// <para>Because this method uses the modified Gram-Schmidt process, the resulting matrix
    /// tends to be numerically unstable. The numeric stability decreases according to the rows
    /// so that the first row is the most stable and the last row is the least stable.</para>
    /// <para>This operation is performed on the rows of the matrix rather than the columns.
    /// If you wish for this operation to be performed on the columns, first transpose the
    /// input and than transpose the output.</para>
    /// </remarks>
    public static void Orthogonalize(in Matrix4 value, out Matrix4 result)
    {
        //Uses the modified Gram-Schmidt process.
        //q1 = m1
        //q2 = m2 - ((q1 ⋅ m2) / (q1 ⋅ q1)) * q1
        //q3 = m3 - ((q1 ⋅ m3) / (q1 ⋅ q1)) * q1 - ((q2 ⋅ m3) / (q2 ⋅ q2)) * q2
        //q4 = m4 - ((q1 ⋅ m4) / (q1 ⋅ q1)) * q1 - ((q2 ⋅ m4) / (q2 ⋅ q2)) * q2 - ((q3 ⋅ m4) / (q3 ⋅ q3)) * q3

        result = value;

        //By separating the above algorithm into multiple lines, we actually increase accuracy.
        var row1 = result.Row1;
        var row2 = result.Row2;
        var row3 = result.Row3;
        var row4 = result.Row4;

        row2 -= (Vector4.Dot(row1, row2) / Vector4.Dot(row1, row1)) * row1;

        row3 -= (Vector4.Dot(row1, row3) / Vector4.Dot(row1, row1)) * row1;
        row3 -= (Vector4.Dot(row2, row3) / Vector4.Dot(row2, row2)) * row2;

        row4 -= (Vector4.Dot(row1, row4) / Vector4.Dot(row1, row1)) * row1;
        row4 -= (Vector4.Dot(row2, row4) / Vector4.Dot(row2, row2)) * row2;
        row4 -= (Vector4.Dot(row3, row4) / Vector4.Dot(row3, row3)) * row3;

        result.Row2 = row2;
        result.Row3 = row3;
        result.Row4 = row4;
    }

    /// <summary>
    /// Orthogonalizes the specified matrix.
    /// </summary>
    /// <param name="value">The matrix to orthogonalize.</param>
    /// <returns>The orthogonalized matrix.</returns>
    /// <remarks>
    /// <para>Orthogonalization is the process of making all rows orthogonal to each other. This
    /// means that any given row in the matrix will be orthogonal to any other given row in the
    /// matrix.</para>
    /// <para>Because this method uses the modified Gram-Schmidt process, the resulting matrix
    /// tends to be numerically unstable. The numeric stability decreases according to the rows
    /// so that the first row is the most stable and the last row is the least stable.</para>
    /// <para>This operation is performed on the rows of the matrix rather than the columns.
    /// If you wish for this operation to be performed on the columns, first transpose the
    /// input and than transpose the output.</para>
    /// </remarks>
    public static Matrix4 Orthogonalize(Matrix4 value)
    {
        Orthogonalize(value, out var result);
        return result;
    }

    /// <summary>
    /// Orthonormalizes the specified matrix.
    /// </summary>
    /// <param name="value">The matrix to orthonormalize.</param>
    /// <param name="result">When the method completes, contains the orthonormalized matrix.</param>
    /// <remarks>
    /// <para>Orthonormalization is the process of making all rows and columns orthogonal to each
    /// other and making all rows and columns of unit length. This means that any given row will
    /// be orthogonal to any other given row and any given column will be orthogonal to any other
    /// given column. Any given row will not be orthogonal to any given column. Every row and every
    /// column will be of unit length.</para>
    /// <para>Because this method uses the modified Gram-Schmidt process, the resulting matrix
    /// tends to be numerically unstable. The numeric stability decreases according to the rows
    /// so that the first row is the most stable and the last row is the least stable.</para>
    /// <para>This operation is performed on the rows of the matrix rather than the columns.
    /// If you wish for this operation to be performed on the columns, first transpose the
    /// input and than transpose the output.</para>
    /// </remarks>
    public static void Orthonormalize(in Matrix4 value, out Matrix4 result)
    {
        //Uses the modified Gram-Schmidt process.
        //Because we are making unit vectors, we can optimize the math for orthogonalization
        //and simplify the projection operation to remove the division.
        //q1 = m1 / |m1|
        //q2 = (m2 - (q1 ⋅ m2) * q1) / |m2 - (q1 ⋅ m2) * q1|
        //q3 = (m3 - (q1 ⋅ m3) * q1 - (q2 ⋅ m3) * q2) / |m3 - (q1 ⋅ m3) * q1 - (q2 ⋅ m3) * q2|
        //q4 = (m4 - (q1 ⋅ m4) * q1 - (q2 ⋅ m4) * q2 - (q3 ⋅ m4) * q3) / |m4 - (q1 ⋅ m4) * q1 - (q2 ⋅ m4) * q2 - (q3 ⋅ m4) * q3|

        //By separating the above algorithm into multiple lines, we actually increase accuracy.
        var row1 = value.Row1;
        var row2 = value.Row2;
        var row3 = value.Row3;
        var row4 = value.Row4;

        row1.Normalize();

        row2 -= Vector4.Dot(row1, row2) * row1;
        row2.Normalize();

        row3 -= Vector4.Dot(row1, row3) * row1;
        row3 -= Vector4.Dot(row2, row3) * row2;
        row3.Normalize();

        row4 -= Vector4.Dot(row1, row4) * row1;
        row4 -= Vector4.Dot(row2, row4) * row2;
        row4 -= Vector4.Dot(row3, row4) * row3;
        row4.Normalize();

        result = default;
        result.Row1 = row1;
        result.Row2 = row2;
        result.Row3 = row3;
        result.Row4 = row4;
    }

    /// <summary>
    /// Orthonormalizes the specified matrix.
    /// </summary>
    /// <param name="value">The matrix to orthonormalize.</param>
    /// <returns>The orthonormalized matrix.</returns>
    /// <remarks>
    /// <para>Orthonormalization is the process of making all rows and columns orthogonal to each
    /// other and making all rows and columns of unit length. This means that any given row will
    /// be orthogonal to any other given row and any given column will be orthogonal to any other
    /// given column. Any given row will not be orthogonal to any given column. Every row and every
    /// column will be of unit length.</para>
    /// <para>Because this method uses the modified Gram-Schmidt process, the resulting matrix
    /// tends to be numerically unstable. The numeric stability decreases according to the rows
    /// so that the first row is the most stable and the last row is the least stable.</para>
    /// <para>This operation is performed on the rows of the matrix rather than the columns.
    /// If you wish for this operation to be performed on the columns, first transpose the
    /// input and than transpose the output.</para>
    /// </remarks>
    public static Matrix4 Orthonormalize(Matrix4 value)
    {
        Orthonormalize(value, out var result);
        return result;
    }

    /// <summary>
    /// Brings the matrix into upper triangular form using elementary row operations.
    /// </summary>
    /// <param name="value">The matrix to put into upper triangular form.</param>
    /// <param name="result">When the method completes, contains the upper triangular matrix.</param>
    /// <remarks>
    /// If the matrix is not invertible (i.e. its determinant is zero) than the result of this
    /// method may produce <see cref="float.NaN"/> and <see cref="float.PositiveInfinity"/> values.
    /// When the matrix represents a system of linear equations,
    /// then this often means that either no solution exists or an infinite
    /// number of solutions exist.
    /// </remarks>
    public static void UpperTriangularForm(in Matrix4 value, out Matrix4 result)
    {
        //Adapted from the row echelon code.
        result = value;
        int lead = 0;
        int rowcount = 4;
        int columncount = 4;

        for (int r = 0; r < rowcount; ++r)
        {
            if (columncount <= lead)
                return;

            int i = r;

            while (MathF.Abs(result[i, lead]) < MathUtil.ZeroTolerance)
            {
                i++;

                if (i == rowcount)
                {
                    i = r;
                    lead++;

                    if (lead == columncount)
                        return;
                }
            }

            if (i != r)
            {
                result.ExchangeRows(i, r);
            }

            float multiplier = 1f / result[r, lead];

            for (; i < rowcount; ++i)
            {
                if (i != r)
                {
                    result[i, 0] -= result[r, 0] * multiplier * result[i, lead];
                    result[i, 1] -= result[r, 1] * multiplier * result[i, lead];
                    result[i, 2] -= result[r, 2] * multiplier * result[i, lead];
                    result[i, 3] -= result[r, 3] * multiplier * result[i, lead];
                }
            }

            lead++;
        }
    }

    /// <summary>
    /// Brings the matrix into upper triangular form using elementary row operations.
    /// </summary>
    /// <param name="value">The matrix to put into upper triangular form.</param>
    /// <returns>The upper triangular matrix.</returns>
    /// <remarks>
    /// If the matrix is not invertible (i.e. its determinant is zero) than the result of this
    /// method may produce <see cref="float.NaN"/> and <see cref="float.PositiveInfinity"/> values.
    /// When the matrix represents a system of linear equations,
    /// then this often means that either no solution exists or an infinite
    /// number of solutions exist.
    /// </remarks>
    public static Matrix4 UpperTriangularForm(Matrix4 value)
    {
        UpperTriangularForm(value, out var result);
        return result;
    }

    /// <summary>
    /// Brings the matrix into lower triangular form using elementary row operations.
    /// </summary>
    /// <param name="value">The matrix to put into lower triangular form.</param>
    /// <param name="result">When the method completes, contains the lower triangular matrix.</param>
    /// <remarks>
    /// If the matrix is not invertible (i.e. its determinant is zero) than the result of this
    /// method may produce <see cref="float.NaN"/> and <see cref="float.PositiveInfinity"/> values.
    /// When the matrix represents a system of linear equations,
    /// then this often means that either no solution exists or an infinite
    /// number of solutions exist.
    /// </remarks>
    public static void LowerTriangularForm(in Matrix4 value, out Matrix4 result)
    {
        //Adapted from the row echelon code.
        Matrix4 temp = value;
        Transpose(temp, out result);

        int lead = 0;
        int rowcount = 4;
        int columncount = 4;

        for (int r = 0; r < rowcount; ++r)
        {
            if (columncount <= lead)
                return;

            int i = r;

            while (MathF.Abs(result[i, lead]) < MathUtil.ZeroTolerance)
            {
                i++;

                if (i == rowcount)
                {
                    i = r;
                    lead++;

                    if (lead == columncount)
                        return;
                }
            }

            if (i != r)
            {
                result.ExchangeRows(i, r);
            }

            float multiplier = 1f / result[r, lead];

            for (; i < rowcount; ++i)
            {
                if (i != r)
                {
                    result[i, 0] -= result[r, 0] * multiplier * result[i, lead];
                    result[i, 1] -= result[r, 1] * multiplier * result[i, lead];
                    result[i, 2] -= result[r, 2] * multiplier * result[i, lead];
                    result[i, 3] -= result[r, 3] * multiplier * result[i, lead];
                }
            }

            lead++;
        }

        Transpose(result, out result);
    }

    /// <summary>
    /// Brings the matrix into lower triangular form using elementary row operations.
    /// </summary>
    /// <param name="value">The matrix to put into lower triangular form.</param>
    /// <returns>The lower triangular matrix.</returns>
    /// <remarks>
    /// If the matrix is not invertible (i.e. its determinant is zero) than the result of this
    /// method may produce <see cref="float.NaN"/> and <see cref="float.PositiveInfinity"/> values.
    /// When the matrix represents a system of linear equations,
    /// then this often means that either no solution exists or an infinite
    /// number of solutions exist.
    /// </remarks>
    public static Matrix4 LowerTriangularForm(Matrix4 value)
    {
        LowerTriangularForm(value, out var result);
        return result;
    }

    /// <summary>
    /// Brings the matrix into row echelon form using elementary row operations;
    /// </summary>
    /// <param name="value">The matrix to put into row echelon form.</param>
    /// <param name="result">When the method completes, contains the row echelon form of the matrix.</param>
    public static void RowEchelonForm(in Matrix4 value, out Matrix4 result)
    {
        //Source: Wikipedia pseudo code
        //Reference: http://en.wikipedia.org/wiki/Row_echelon_form#Pseudocode

        result = value;
        int lead = 0;
        int rowcount = 4;
        int columncount = 4;

        for (int r = 0; r < rowcount; ++r)
        {
            if (columncount <= lead)
                return;

            int i = r;

            while (MathF.Abs(result[i, lead]) < MathUtil.ZeroTolerance)
            {
                i++;

                if (i == rowcount)
                {
                    i = r;
                    lead++;

                    if (lead == columncount)
                        return;
                }
            }

            if (i != r)
            {
                result.ExchangeRows(i, r);
            }

            float multiplier = 1f / result[r, lead];
            result[r, 0] *= multiplier;
            result[r, 1] *= multiplier;
            result[r, 2] *= multiplier;
            result[r, 3] *= multiplier;

            for (; i < rowcount; ++i)
            {
                if (i != r)
                {
                    result[i, 0] -= result[r, 0] * result[i, lead];
                    result[i, 1] -= result[r, 1] * result[i, lead];
                    result[i, 2] -= result[r, 2] * result[i, lead];
                    result[i, 3] -= result[r, 3] * result[i, lead];
                }
            }

            lead++;
        }
    }

    /// <summary>
    /// Brings the matrix into row echelon form using elementary row operations;
    /// </summary>
    /// <param name="value">The matrix to put into row echelon form.</param>
    /// <returns>When the method completes, contains the row echelon form of the matrix.</returns>
    public static Matrix4 RowEchelonForm(Matrix4 value)
    {
        RowEchelonForm(value, out var result);
        return result;
    }

    /// <summary>
    /// Brings the matrix into reduced row echelon form using elementary row operations.
    /// </summary>
    /// <param name="value">The matrix to put into reduced row echelon form.</param>
    /// <param name="augment">The fifth column of the matrix.</param>
    /// <param name="result">When the method completes, contains the resultant matrix after the operation.</param>
    /// <param name="augmentResult">When the method completes, contains the resultant fifth column of the matrix.</param>
    /// <remarks>
    /// <para>The fifth column is often called the agumented part of the matrix. This is because the fifth
    /// column is really just an extension of the matrix so that there is a place to put all of the
    /// non-zero components after the operation is complete.</para>
    /// <para>Often times the resultant matrix will the identity matrix or a matrix similar to the identity
    /// matrix. Sometimes, however, that is not possible and numbers other than zero and one may appear.</para>
    /// <para>This method can be used to solve systems of linear equations. Upon completion of this method,
    /// the <paramref name="augmentResult"/> will contain the solution for the system. It is up to the user
    /// to analyze both the input and the result to determine if a solution really exists.</para>
    /// </remarks>
    public static void ReducedRowEchelonForm(in Matrix4 value, in Vector4 augment, out Matrix4 result, out Vector4 augmentResult)
    {
        //Source: http://rosettacode.org
        //Reference: http://rosettacode.org/wiki/Reduced_row_echelon_form

        float[,] matrix = new float[4, 5];

        matrix[0, 0] = value[0, 0];
        matrix[0, 1] = value[0, 1];
        matrix[0, 2] = value[0, 2];
        matrix[0, 3] = value[0, 3];
        matrix[0, 4] = augment[0];

        matrix[1, 0] = value[1, 0];
        matrix[1, 1] = value[1, 1];
        matrix[1, 2] = value[1, 2];
        matrix[1, 3] = value[1, 3];
        matrix[1, 4] = augment[1];

        matrix[2, 0] = value[2, 0];
        matrix[2, 1] = value[2, 1];
        matrix[2, 2] = value[2, 2];
        matrix[2, 3] = value[2, 3];
        matrix[2, 4] = augment[2];

        matrix[3, 0] = value[3, 0];
        matrix[3, 1] = value[3, 1];
        matrix[3, 2] = value[3, 2];
        matrix[3, 3] = value[3, 3];
        matrix[3, 4] = augment[3];

        int lead = 0;
        int rowcount = 4;
        int columncount = 5;

        for (int r = 0; r < rowcount; r++)
        {
            if (columncount <= lead)
                break;

            int i = r;

            while (matrix[i, lead] == 0)
            {
                i++;

                if (i != rowcount) continue;
                i = r;
                lead++;

                if (columncount == lead)
                    break;
            }

            for (int j = 0; j < columncount; j++)
            {
                (matrix[r, j], matrix[i, j]) = (matrix[i, j], matrix[r, j]);
            }

            float div = matrix[r, lead];

            for (int j = 0; j < columncount; j++)
            {
                matrix[r, j] /= div;
            }

            for (int j = 0; j < rowcount; j++)
            {
                if (j == r) continue;
                float sub = matrix[j, lead];
                for (int k = 0; k < columncount; k++) matrix[j, k] -= (sub * matrix[r, k]);
            }

            lead++;
        }

        result.M11 = matrix[0, 0];
        result.M12 = matrix[0, 1];
        result.M13 = matrix[0, 2];
        result.M14 = matrix[0, 3];

        result.M21 = matrix[1, 0];
        result.M22 = matrix[1, 1];
        result.M23 = matrix[1, 2];
        result.M24 = matrix[1, 3];

        result.M31 = matrix[2, 0];
        result.M32 = matrix[2, 1];
        result.M33 = matrix[2, 2];
        result.M34 = matrix[2, 3];

        result.M41 = matrix[3, 0];
        result.M42 = matrix[3, 1];
        result.M43 = matrix[3, 2];
        result.M44 = matrix[3, 3];

        augmentResult.X = matrix[0, 4];
        augmentResult.Y = matrix[1, 4];
        augmentResult.Z = matrix[2, 4];
        augmentResult.W = matrix[3, 4];
    }

    /// <summary>
    /// Creates a spherical billboard that rotates around a specified object position.
    /// </summary>
    /// <param name="objectPosition">The position of the object around which the billboard will rotate.</param>
    /// <param name="cameraPosition">The position of the camera.</param>
    /// <param name="cameraUpVector">The up vector of the camera.</param>
    /// <param name="cameraForwardVector">The forward vector of the camera.</param>
    /// <param name="result">When the method completes, contains the created billboard matrix.</param>
    public static void Billboard(in Vector3 objectPosition, in Vector3 cameraPosition, in Vector3 cameraUpVector, in Vector3 cameraForwardVector, out Matrix4 result)
    {
        Vector3 difference = objectPosition - cameraPosition;

        float lengthSq = difference.LengthSquared();
        if (lengthSq < MathUtil.ZeroTolerance)
            difference = -cameraForwardVector;
        else
            difference *= 1.0f / MathF.Sqrt(lengthSq);

        var crossed = Vector3.Cross(cameraUpVector, difference);
        crossed.Normalize();
        var final = Vector3.Cross(difference, crossed);

        result.M11 = crossed.X;
        result.M12 = crossed.Y;
        result.M13 = crossed.Z;
        result.M14 = 0.0f;
        result.M21 = final.X;
        result.M22 = final.Y;
        result.M23 = final.Z;
        result.M24 = 0.0f;
        result.M31 = difference.X;
        result.M32 = difference.Y;
        result.M33 = difference.Z;
        result.M34 = 0.0f;
        result.M41 = objectPosition.X;
        result.M42 = objectPosition.Y;
        result.M43 = objectPosition.Z;
        result.M44 = 1.0f;
    }

    /// <summary>
    /// Creates a spherical billboard that rotates around a specified object position.
    /// </summary>
    /// <param name="objectPosition">The position of the object around which the billboard will rotate.</param>
    /// <param name="cameraPosition">The position of the camera.</param>
    /// <param name="cameraUpVector">The up vector of the camera.</param>
    /// <param name="cameraForwardVector">The forward vector of the camera.</param>
    /// <returns>The created billboard matrix.</returns>
    public static Matrix4 Billboard(Vector3 objectPosition, Vector3 cameraPosition, Vector3 cameraUpVector, Vector3 cameraForwardVector)
    {
        Billboard(objectPosition, cameraPosition, cameraUpVector, cameraForwardVector, out var result);
        return result;
    }

    /// <summary>
    /// Creates a look-at matrix.
    /// </summary>
    /// <param name="eye">The position of the viewer's eye.</param>
    /// <param name="target">The camera look-at target.</param>
    /// <param name="up">The camera's up vector.</param>
    /// <param name="result">When the method completes, contains the created look-at matrix.</param>
    public static void LookAt(in Vector3 eye, in Vector3 target, in Vector3 up, out Matrix4 result)
    {
        var zaxis = Vector3.Subtract(target, eye); zaxis.Normalize();
        var xaxis = Vector3.Cross(up, zaxis); xaxis.Normalize();
        var yaxis = Vector3.Cross(zaxis, xaxis);

        result = default;
        result.M11 = xaxis.X; result.M21 = xaxis.Y; result.M31 = xaxis.Z;
        result.M12 = yaxis.X; result.M22 = yaxis.Y; result.M32 = yaxis.Z;
        result.M13 = zaxis.X; result.M23 = zaxis.Y; result.M33 = zaxis.Z;

        result.M41 = Vector3.Dot(xaxis, eye);
        result.M42 = Vector3.Dot(yaxis, eye);
        result.M43 = Vector3.Dot(zaxis, eye);

        result.M41 = -result.M41;
        result.M42 = -result.M42;
        result.M43 = -result.M43;
    }

    /// <summary>
    /// Creates a left-handed, look-at matrix.
    /// </summary>
    /// <param name="eye">The position of the viewer's eye.</param>
    /// <param name="target">The camera look-at target.</param>
    /// <param name="up">The camera's up vector.</param>
    /// <returns>The created look-at matrix.</returns>
    public static Matrix4 LookAt(Vector3 eye, Vector3 target, Vector3 up)
    {
        LookAt(eye, target, up, out var result);
        return result;
    }

    /// <summary>
    /// Creates a left-handed, orthographic projection matrix.
    /// </summary>
    /// <param name="width">Width of the viewing volume.</param>
    /// <param name="height">Height of the viewing volume.</param>
    /// <param name="znear">Minimum z-value of the viewing volume.</param>
    /// <param name="zfar">Maximum z-value of the viewing volume.</param>
    /// <param name="result">When the method completes, contains the created projection matrix.</param>
    public static void Ortho(float width, float height, float znear, float zfar, out Matrix4 result)
    {
        float halfWidth = width * 0.5f;
        float halfHeight = height * 0.5f;

        OrthoOffCenter(-halfWidth, halfWidth, -halfHeight, halfHeight, znear, zfar, out result);
    }

    /// <summary>
    /// Creates a left-handed, orthographic projection matrix.
    /// </summary>
    /// <param name="width">Width of the viewing volume.</param>
    /// <param name="height">Height of the viewing volume.</param>
    /// <param name="znear">Minimum z-value of the viewing volume.</param>
    /// <param name="zfar">Maximum z-value of the viewing volume.</param>
    /// <returns>The created projection matrix.</returns>
    public static Matrix4 Ortho(float width, float height, float znear, float zfar)
    {
        Ortho(width, height, znear, zfar, out var result);
        return result;
    }

    /// <summary>
    /// Creates a left-handed, customized orthographic projection matrix.
    /// </summary>
    /// <param name="left">Minimum x-value of the viewing volume.</param>
    /// <param name="right">Maximum x-value of the viewing volume.</param>
    /// <param name="bottom">Minimum y-value of the viewing volume.</param>
    /// <param name="top">Maximum y-value of the viewing volume.</param>
    /// <param name="znear">Minimum z-value of the viewing volume.</param>
    /// <param name="zfar">Maximum z-value of the viewing volume.</param>
    /// <param name="result">When the method completes, contains the created projection matrix.</param>
    public static void OrthoOffCenter(float left, float right, float bottom, float top, float znear, float zfar, out Matrix4 result)
    {
        float zRange = 1.0f / (zfar - znear);

        result = Matrix4.Identity;
        result.M11 = 2.0f / (right - left);
        result.M22 = 2.0f / (top - bottom);
        result.M33 = zRange;
        result.M14 = (left + right) / (left - right);
        result.M24 = (top + bottom) / (bottom - top);
        result.M34 = -znear * zRange;
    }

    /// <summary>
    /// Creates a left-handed, customized orthographic projection matrix.
    /// </summary>
    /// <param name="left">Minimum x-value of the viewing volume.</param>
    /// <param name="right">Maximum x-value of the viewing volume.</param>
    /// <param name="bottom">Minimum y-value of the viewing volume.</param>
    /// <param name="top">Maximum y-value of the viewing volume.</param>
    /// <param name="znear">Minimum z-value of the viewing volume.</param>
    /// <param name="zfar">Maximum z-value of the viewing volume.</param>
    /// <returns>The created projection matrix.</returns>
    public static Matrix4 OrthoOffCenter(float left, float right, float bottom, float top, float znear, float zfar)
    {
        OrthoOffCenter(left, right, bottom, top, znear, zfar, out var result);
        return result;
    }

    /// <summary>
    /// Creates a left-handed, perspective projection matrix.
    /// </summary>
    /// <param name="width">Width of the viewing volume.</param>
    /// <param name="height">Height of the viewing volume.</param>
    /// <param name="znear">Minimum z-value of the viewing volume.</param>
    /// <param name="zfar">Maximum z-value of the viewing volume.</param>
    /// <param name="result">When the method completes, contains the created projection matrix.</param>
    public static void Perspective(float width, float height, float znear, float zfar, out Matrix4 result)
    {
        float halfWidth = width * 0.5f;
        float halfHeight = height * 0.5f;

        PerspectiveOffCenter(-halfWidth, halfWidth, -halfHeight, halfHeight, znear, zfar, out result);
    }

    /// <summary>
    /// Creates a left-handed, perspective projection matrix.
    /// </summary>
    /// <param name="width">Width of the viewing volume.</param>
    /// <param name="height">Height of the viewing volume.</param>
    /// <param name="znear">Minimum z-value of the viewing volume.</param>
    /// <param name="zfar">Maximum z-value of the viewing volume.</param>
    /// <returns>The created projection matrix.</returns>
    public static Matrix4 Perspective(float width, float height, float znear, float zfar)
    {
        Perspective(width, height, znear, zfar, out var result);
        return result;
    }

    /// <summary>
    /// Creates a left-handed, perspective projection matrix based on a field of view.
    /// </summary>
    /// <param name="fov">Field of view in the y direction, in radians.</param>
    /// <param name="aspect">Aspect ratio, defined as view space width divided by height.</param>
    /// <param name="znear">Minimum z-value of the viewing volume.</param>
    /// <param name="zfar">Maximum z-value of the viewing volume.</param>
    /// <param name="result">When the method completes, contains the created projection matrix.</param>
    public static void PerspectiveFov(float fov, float aspect, float znear, float zfar, out Matrix4 result)
    {
        float yScale = (float)(1.0 / Math.Tan(fov * 0.5f));
        float xScale = yScale / aspect;

        float halfWidth = znear / xScale;
        float halfHeight = znear / yScale;

        PerspectiveOffCenter(-halfWidth, halfWidth, -halfHeight, halfHeight, znear, zfar, out result);
    }

    /// <summary>
    /// Creates a left-handed, perspective projection matrix based on a field of view.
    /// </summary>
    /// <param name="fov">Field of view in the y direction, in radians.</param>
    /// <param name="aspect">Aspect ratio, defined as view space width divided by height.</param>
    /// <param name="znear">Minimum z-value of the viewing volume.</param>
    /// <param name="zfar">Maximum z-value of the viewing volume.</param>
    /// <returns>The created projection matrix.</returns>
    public static Matrix4 PerspectiveFov(float fov, float aspect, float znear, float zfar)
    {
        PerspectiveFov(fov, aspect, znear, zfar, out var result);
        return result;
    }

    /// <summary>
    /// Creates a left-handed, customized perspective projection matrix.
    /// </summary>
    /// <param name="left">Minimum x-value of the viewing volume.</param>
    /// <param name="right">Maximum x-value of the viewing volume.</param>
    /// <param name="bottom">Minimum y-value of the viewing volume.</param>
    /// <param name="top">Maximum y-value of the viewing volume.</param>
    /// <param name="znear">Minimum z-value of the viewing volume.</param>
    /// <param name="zfar">Maximum z-value of the viewing volume.</param>
    /// <param name="result">When the method completes, contains the created projection matrix.</param>
    public static void PerspectiveOffCenter(float left, float right, float bottom, float top, float znear, float zfar, out Matrix4 result)
    {
        float zRange = zfar / (zfar - znear);

        result = new Matrix4();
        result.M11 = 2.0f * znear / (right - left);
        result.M22 = 2.0f * znear / (top - bottom);
        result.M31 = (left + right) / (left - right);
        result.M32 = (top + bottom) / (bottom - top);
        result.M33 = zRange;
        result.M34 = 1.0f;
        result.M43 = -znear * zRange;
    }

    /// <summary>
    /// Creates a left-handed, customized perspective projection matrix.
    /// </summary>
    /// <param name="left">Minimum x-value of the viewing volume.</param>
    /// <param name="right">Maximum x-value of the viewing volume.</param>
    /// <param name="bottom">Minimum y-value of the viewing volume.</param>
    /// <param name="top">Maximum y-value of the viewing volume.</param>
    /// <param name="znear">Minimum z-value of the viewing volume.</param>
    /// <param name="zfar">Maximum z-value of the viewing volume.</param>
    /// <returns>The created projection matrix.</returns>
    public static Matrix4 PerspectiveOffCenter(float left, float right, float bottom, float top, float znear, float zfar)
    {
        PerspectiveOffCenter(left, right, bottom, top, znear, zfar, out var result);
        return result;
    }

    /// <summary>
    /// Builds a matrix that can be used to reflect vectors about a plane.
    /// </summary>
    /// <param name="plane">The plane for which the reflection occurs. This parameter is assumed to be normalized.</param>
    /// <param name="result">When the method completes, contains the reflection matrix.</param>
    public static void Reflection(in Plane plane, out Matrix4 result)
    {
        float x = plane.Normal.X;
        float y = plane.Normal.Y;
        float z = plane.Normal.Z;
        float x2 = -2.0f * x;
        float y2 = -2.0f * y;
        float z2 = -2.0f * z;

        result.M11 = (x2 * x) + 1.0f;
        result.M12 = y2 * x;
        result.M13 = z2 * x;
        result.M14 = 0.0f;
        result.M21 = x2 * y;
        result.M22 = (y2 * y) + 1.0f;
        result.M23 = z2 * y;
        result.M24 = 0.0f;
        result.M31 = x2 * z;
        result.M32 = y2 * z;
        result.M33 = (z2 * z) + 1.0f;
        result.M34 = 0.0f;
        result.M41 = x2 * plane.D;
        result.M42 = y2 * plane.D;
        result.M43 = z2 * plane.D;
        result.M44 = 1.0f;
    }

    /// <summary>
    /// Builds a matrix that can be used to reflect vectors about a plane.
    /// </summary>
    /// <param name="plane">The plane for which the reflection occurs. This parameter is assumed to be normalized.</param>
    /// <returns>The reflection matrix.</returns>
    public static Matrix4 Reflection(Plane plane)
    {
        Reflection(plane, out var result);
        return result;
    }

    /// <summary>
    /// Creates a matrix that flattens geometry into a shadow.
    /// </summary>
    /// <param name="light">The light direction. If the W component is 0, the light is directional light; if the
    /// W component is 1, the light is a point light.</param>
    /// <param name="plane">The plane onto which to project the geometry as a shadow. This parameter is assumed to be normalized.</param>
    /// <param name="result">When the method completes, contains the shadow matrix.</param>
    public static void Shadow(in Vector4 light, in Plane plane, out Matrix4 result)
    {
        float dot = (plane.Normal.X * light.X) + (plane.Normal.Y * light.Y) + (plane.Normal.Z * light.Z) + (plane.D * light.W);
        float x = -plane.Normal.X;
        float y = -plane.Normal.Y;
        float z = -plane.Normal.Z;
        float d = -plane.D;

        result.M11 = (x * light.X) + dot;
        result.M21 = y * light.X;
        result.M31 = z * light.X;
        result.M41 = d * light.X;
        result.M12 = x * light.Y;
        result.M22 = (y * light.Y) + dot;
        result.M32 = z * light.Y;
        result.M42 = d * light.Y;
        result.M13 = x * light.Z;
        result.M23 = y * light.Z;
        result.M33 = (z * light.Z) + dot;
        result.M43 = d * light.Z;
        result.M14 = x * light.W;
        result.M24 = y * light.W;
        result.M34 = z * light.W;
        result.M44 = (d * light.W) + dot;
    }

    /// <summary>
    /// Creates a matrix that flattens geometry into a shadow.
    /// </summary>
    /// <param name="light">The light direction. If the W component is 0, the light is directional light; if the
    /// W component is 1, the light is a point light.</param>
    /// <param name="plane">The plane onto which to project the geometry as a shadow. This parameter is assumed to be normalized.</param>
    /// <returns>The shadow matrix.</returns>
    public static Matrix4 Shadow(Vector4 light, Plane plane)
    {
        Shadow(light, plane, out var result);
        return result;
    }

    /// <summary>
    /// Creates a matrix that scales along the x-axis, y-axis, and y-axis.
    /// </summary>
    /// <param name="scale">Scaling factor for all three axes.</param>
    /// <param name="result">When the method completes, contains the created scaling matrix.</param>
    public static void Scaling(in Vector3 scale, out Matrix4 result)
    {
        Scaling(scale.X, scale.Y, scale.Z, out result);
    }

    /// <summary>
    /// Creates a matrix that scales along the x-axis, y-axis, and y-axis.
    /// </summary>
    /// <param name="scale">Scaling factor for all three axes.</param>
    /// <returns>The created scaling matrix.</returns>
    public static Matrix4 Scaling(Vector3 scale)
    {
        Scaling(scale, out var result);
        return result;
    }

    /// <summary>
    /// Creates a matrix that scales along the x-axis, y-axis, and y-axis.
    /// </summary>
    /// <param name="x">Scaling factor that is applied along the x-axis.</param>
    /// <param name="y">Scaling factor that is applied along the y-axis.</param>
    /// <param name="z">Scaling factor that is applied along the z-axis.</param>
    /// <param name="result">When the method completes, contains the created scaling matrix.</param>
    public static void Scaling(float x, float y, float z, out Matrix4 result)
    {
        result = Identity;
        result.M11 = x;
        result.M22 = y;
        result.M33 = z;
    }

    /// <summary>
    /// Creates a matrix that scales along the x-axis, y-axis, and z-axis.
    /// </summary>
    /// <param name="x">Scaling factor that is applied along the x-axis.</param>
    /// <param name="y">Scaling factor that is applied along the y-axis.</param>
    /// <param name="z">Scaling factor that is applied along the z-axis.</param>
    /// <returns>The created scaling matrix.</returns>
    public static Matrix4 Scaling(float x, float y, float z)
    {
        Scaling(x, y, z, out var result);
        return result;
    }

    public static void Scaling(in Vector2 scale, out Matrix4 result)
    {
        Scaling(scale.X, scale.Y, out result);
    }

    /// <summary>
    /// Creates a matrix that scales along the x-axis, y-axis.
    /// </summary>
    /// <param name="scale">Scaling factor for all three axes.</param>
    /// <returns>The created scaling matrix.</returns>
    public static Matrix4 Scaling(Vector2 scale)
    {
        Scaling(scale, out var result);
        return result;
    }

    /// <summary>
    /// Creates a matrix that scales along the x-axis, y-axis.
    /// </summary>
    /// <param name="x">Scaling factor that is applied along the x-axis.</param>
    /// <param name="y">Scaling factor that is applied along the y-axis.</param>
    /// <param name="result">When the method completes, contains the created scaling matrix.</param>
    public static void Scaling(float x, float y, out Matrix4 result)
    {
        result = Identity;
        result.M11 = x;
        result.M22 = y;
    }

    /// <summary>
    /// Creates a matrix that scales along the x-axis, y-axis.
    /// </summary>
    /// <param name="x">Scaling factor that is applied along the x-axis.</param>
    /// <param name="y">Scaling factor that is applied along the y-axis.</param>
    /// <returns>The created scaling matrix.</returns>
    public static Matrix4 Scaling(float x, float y)
    {
        Scaling(x, y, out var result);
        return result;
    }

    /// <summary>
    /// Creates a matrix that uniformally scales along all three axis.
    /// </summary>
    /// <param name="scale">The uniform scale that is applied along all axis.</param>
    /// <param name="result">When the method completes, contains the created scaling matrix.</param>
    public static void Scaling(float scale, out Matrix4 result)
    {
        result = Identity;
        result.M11 = result.M22 = result.M33 = scale;
    }

    /// <summary>
    /// Creates a matrix that uniformally scales along all three axis.
    /// </summary>
    /// <param name="scale">The uniform scale that is applied along all axis.</param>
    /// <returns>The created scaling matrix.</returns>
    public static Matrix4 Scaling(float scale)
    {
        Scaling(scale, out var result);
        return result;
    }

    /// <summary>
    /// Creates a matrix that rotates around the x-axis.
    /// </summary>
    /// <param name="angle">Angle of rotation in radians. Angles are measured clockwise when looking along the rotation axis toward the origin.</param>
    /// <param name="result">When the method completes, contains the created rotation matrix.</param>
    public static void RotationX(float angle, out Matrix4 result)
    {
        float cos = MathF.Cos(angle);
        float sin = MathF.Sin(angle);

        result = Identity;
        result.M22 = cos;
        result.M32 = sin;
        result.M23 = -sin;
        result.M33 = cos;
    }

    /// <summary>
    /// Creates a matrix that rotates around the x-axis.
    /// </summary>
    /// <param name="angle">Angle of rotation in radians. Angles are measured clockwise when looking along the rotation axis toward the origin.</param>
    /// <returns>The created rotation matrix.</returns>
    public static Matrix4 RotationX(float angle)
    {
        RotationX(angle, out var result);
        return result;
    }

    /// <summary>
    /// Creates a matrix that rotates around the y-axis.
    /// </summary>
    /// <param name="angle">Angle of rotation in radians. Angles are measured clockwise when looking along the rotation axis toward the origin.</param>
    /// <param name="result">When the method completes, contains the created rotation matrix.</param>
    public static void RotationY(float angle, out Matrix4 result)
    {
        float cos = MathF.Cos(angle);
        float sin = MathF.Sin(angle);

        result = Identity;
        result.M11 = cos;
        result.M31 = -sin;
        result.M13 = sin;
        result.M33 = cos;
    }

    /// <summary>
    /// Creates a matrix that rotates around the y-axis.
    /// </summary>
    /// <param name="angle">Angle of rotation in radians. Angles are measured clockwise when looking along the rotation axis toward the origin.</param>
    /// <returns>The created rotation matrix.</returns>
    public static Matrix4 RotationY(float angle)
    {
        RotationY(angle, out var result);
        return result;
    }

    /// <summary>
    /// Creates a matrix that rotates around the z-axis.
    /// </summary>
    /// <param name="angle">Angle of rotation in radians. Angles are measured clockwise when looking along the rotation axis toward the origin.</param>
    /// <param name="result">When the method completes, contains the created rotation matrix.</param>
    public static void RotationZ(float angle, out Matrix4 result)
    {
        float cos = MathF.Cos(angle);
        float sin = MathF.Sin(angle);

        result = Identity;
        result.M11 = cos;
        result.M21 = sin;
        result.M12 = -sin;
        result.M22 = cos;
    }

    /// <summary>
    /// Creates a matrix that rotates around the z-axis.
    /// </summary>
    /// <param name="angle">Angle of rotation in radians. Angles are measured clockwise when looking along the rotation axis toward the origin.</param>
    /// <returns>The created rotation matrix.</returns>
    public static Matrix4 RotationZ(float angle)
    {
        RotationZ(angle, out var result);
        return result;
    }

    /// <summary>
    /// Creates a matrix that rotates around an arbitary axis.
    /// </summary>
    /// <param name="axis">The axis around which to rotate. This parameter is assumed to be normalized.</param>
    /// <param name="angle">Angle of rotation in radians. Angles are measured clockwise when looking along the rotation axis toward the origin.</param>
    /// <param name="result">When the method completes, contains the created rotation matrix.</param>
    public static void RotationAxis(in Vector3 axis, float angle, out Matrix4 result)
    {
        float x = axis.X;
        float y = axis.Y;
        float z = axis.Z;
        float cos = MathF.Cos(angle);
        float sin = MathF.Sin(angle);
        float xx = x * x;
        float yy = y * y;
        float zz = z * z;
        float xy = x * y;
        float xz = x * z;
        float yz = y * z;

        result = Identity;
        result.M11 = xx + (cos * (1.0f - xx));
        result.M12 = (xy - (cos * xy)) + (sin * z);
        result.M13 = (xz - (cos * xz)) - (sin * y);
        result.M21 = (xy - (cos * xy)) - (sin * z);
        result.M22 = yy + (cos * (1.0f - yy));
        result.M23 = (yz - (cos * yz)) + (sin * x);
        result.M31 = (xz - (cos * xz)) + (sin * y);
        result.M32 = (yz - (cos * yz)) - (sin * x);
        result.M33 = zz + (cos * (1.0f - zz));
    }

    /// <summary>
    /// Creates a matrix that rotates around an arbitary axis.
    /// </summary>
    /// <param name="axis">The axis around which to rotate. This parameter is assumed to be normalized.</param>
    /// <param name="angle">Angle of rotation in radians. Angles are measured clockwise when looking along the rotation axis toward the origin.</param>
    /// <returns>The created rotation matrix.</returns>
    public static Matrix4 RotationAxis(Vector3 axis, float angle)
    {
        RotationAxis(axis, angle, out var result);
        return result;
    }

    /// <summary>
    /// Creates a rotation matrix from a quaternion.
    /// </summary>
    /// <param name="rotation">The quaternion to use to build the matrix.</param>
    /// <param name="result">The created rotation matrix.</param>
    public static void RotationQuaternion(in Quaternion rotation, out Matrix4 result)
    {
        float xx = rotation.X * rotation.X;
        float yy = rotation.Y * rotation.Y;
        float zz = rotation.Z * rotation.Z;
        float xy = rotation.X * rotation.Y;
        float zw = rotation.Z * rotation.W;
        float zx = rotation.Z * rotation.X;
        float yw = rotation.Y * rotation.W;
        float yz = rotation.Y * rotation.Z;
        float xw = rotation.X * rotation.W;

        result = Identity;
        result.M11 = 1.0f - (2.0f * (yy + zz));
        result.M12 = 2.0f * (xy + zw);
        result.M13 = 2.0f * (zx - yw);
        result.M21 = 2.0f * (xy - zw);
        result.M22 = 1.0f - (2.0f * (zz + xx));
        result.M23 = 2.0f * (yz + xw);
        result.M31 = 2.0f * (zx + yw);
        result.M32 = 2.0f * (yz - xw);
        result.M33 = 1.0f - (2.0f * (yy + xx));
    }

    public static Matrix4 RotationQuaternion(Quaternion rotation)
    {
        RotationQuaternion(rotation, out var result);
        return result;
    }

    /// <summary>
    /// Creates a matrix that contains both the X, Y and Z rotation, as well as scaling and translation. Note: This function is NOT thead safe.
    /// </summary>
    /// <param name="scaling">The scaling.</param>
    /// <param name="rotation">Angle of rotation in radians. Angles are measured clockwise when looking along the rotation axis toward the origin.</param>
    /// <param name="translation">The translation.</param>
    /// <param name="result">When the method completes, contains the created rotation matrix.</param>
    public static void Transformation(in Vector3 scaling, in Quaternion rotation, in Vector3 translation, out Matrix4 result)
    {
        // Equivalent to:
        //result =
        //    Matrix.Scaling(scaling)
        //    *Matrix.RotationX(rotation.X)
        //    *Matrix.RotationY(rotation.Y)
        //    *Matrix.RotationZ(rotation.Z)
        //    *Matrix.Position(translation);

        // Rotation
        float xx = rotation.X * rotation.X;
        float yy = rotation.Y * rotation.Y;
        float zz = rotation.Z * rotation.Z;
        float xy = rotation.X * rotation.Y;
        float zw = rotation.Z * rotation.W;
        float zx = rotation.Z * rotation.X;
        float yw = rotation.Y * rotation.W;
        float yz = rotation.Y * rotation.Z;
        float xw = rotation.X * rotation.W;

        result.M11 = 1.0f - (2.0f * (yy + zz));
        result.M12 = 2.0f * (xy + zw);
        result.M13 = 2.0f * (zx - yw);
        result.M21 = 2.0f * (xy - zw);
        result.M22 = 1.0f - (2.0f * (zz + xx));
        result.M23 = 2.0f * (yz + xw);
        result.M31 = 2.0f * (zx + yw);
        result.M32 = 2.0f * (yz - xw);
        result.M33 = 1.0f - (2.0f * (yy + xx));

        // Position
        result.M41 = translation.X;
        result.M42 = translation.Y;
        result.M43 = translation.Z;

        // Scale
        if (scaling.X != 1.0f)
        {
            result.M11 *= scaling.X;
            result.M12 *= scaling.X;
            result.M13 *= scaling.X;
        }
        if (scaling.Y != 1.0f)
        {
            result.M21 *= scaling.Y;
            result.M22 *= scaling.Y;
            result.M23 *= scaling.Y;
        }
        if (scaling.Z != 1.0f)
        {
            result.M31 *= scaling.Z;
            result.M32 *= scaling.Z;
            result.M33 *= scaling.Z;
        }

        result.M14 = 0.0f;
        result.M24 = 0.0f;
        result.M34 = 0.0f;
        result.M44 = 1.0f;
    }

    /// <summary>
    /// Creates a rotation matrix with a specified yaw, pitch, and roll.
    /// </summary>
    /// <param name="yaw">Yaw around the y-axis, in radians.</param>
    /// <param name="pitch">Pitch around the x-axis, in radians.</param>
    /// <param name="roll">Roll around the z-axis, in radians.</param>
    /// <param name="result">When the method completes, contains the created rotation matrix.</param>
    public static void RotationYawPitchRoll(float yaw, float pitch, float roll, out Matrix4 result)
    {
        Quaternion.RotationYawPitchRoll(yaw, pitch, roll, out var quaternion);
        RotationQuaternion(quaternion, out result);
    }

    /// <summary>
    /// Creates a rotation matrix with a specified yaw, pitch, and roll.
    /// </summary>
    /// <param name="yaw">Yaw around the y-axis, in radians.</param>
    /// <param name="pitch">Pitch around the x-axis, in radians.</param>
    /// <param name="roll">Roll around the z-axis, in radians.</param>
    /// <returns>The created rotation matrix.</returns>
    public static Matrix4 RotationYawPitchRoll(float yaw, float pitch, float roll)
    {
        RotationYawPitchRoll(yaw, pitch, roll, out var result);
        return result;
    }

    /// <summary>
    /// Creates a translation matrix using the specified offsets.
    /// </summary>
    /// <param name="value">The offset for all three coordinate planes.</param>
    /// <param name="result">When the method completes, contains the created translation matrix.</param>
    public static void Translation(in Vector3 value, out Matrix4 result)
    {
        Translation(value.X, value.Y, value.Z, out result);
    }

    /// <summary>
    /// Creates a translation matrix using the specified offsets.
    /// </summary>
    /// <param name="value">The offset for all three coordinate planes.</param>
    /// <returns>The created translation matrix.</returns>
    public static Matrix4 Translation(Vector3 value)
    {
        Translation(value, out var result);
        return result;
    }

    /// <summary>
    /// Creates a translation matrix using the specified offsets.
    /// </summary>
    /// <param name="x">X-coordinate offset.</param>
    /// <param name="y">Y-coordinate offset.</param>
    /// <param name="z">Z-coordinate offset.</param>
    /// <param name="result">When the method completes, contains the created translation matrix.</param>
    public static void Translation(float x, float y, float z, out Matrix4 result)
    {
        result = Identity;
        result.M14 = x;
        result.M24 = y;
        result.M34 = z;
    }

    /// <summary>
    /// Creates a translation matrix using the specified offsets.
    /// </summary>
    /// <param name="x">X-coordinate offset.</param>
    /// <param name="y">Y-coordinate offset.</param>
    /// <param name="z">Z-coordinate offset.</param>
    /// <returns>The created translation matrix.</returns>
    public static Matrix4 Translation(float x, float y, float z)
    {
        Translation(x, y, z, out var result);
        return result;
    }

    /// <summary>
    /// Creates a translation matrix using the specified offsets.
    /// </summary>
    /// <param name="value">The offset for all two coordinate planes.</param>
    /// <param name="result">When the method completes, contains the created translation matrix.</param>
    public static void Translation(in Vector2 value, out Matrix4 result)
    {
        Translation(value.X, value.Y, out result);
    }

    /// <summary>
    /// Creates a translation matrix using the specified offsets.
    /// </summary>
    /// <param name="value">The offset for all two coordinate planes.</param>
    /// <returns>The created translation matrix.</returns>
    public static Matrix4 Translation(Vector2 value)
    {
        Translation(value, out var result);
        return result;
    }

    /// <summary>
    /// Creates a translation matrix using the specified offsets.
    /// </summary>
    /// <param name="x">X-coordinate offset.</param>
    /// <param name="y">Y-coordinate offset.</param>
    /// <param name="result">When the method completes, contains the created translation matrix.</param>
    public static void Translation(float x, float y, out Matrix4 result)
    {
        result = Identity;
        result.M14 = x;
        result.M24 = y;
    }

    /// <summary>
    /// Creates a translation matrix using the specified offsets.
    /// </summary>
    /// <param name="x">X-coordinate offset.</param>
    /// <param name="y">Y-coordinate offset.</param>
    /// <param name="z">Z-coordinate offset.</param>
    /// <returns>The created translation matrix.</returns>
    public static Matrix4 Translation(float x, float y)
    {
        Translation(x, y, out var result);
        return result;
    }

    /// <summary>
    /// Creates a 3D affine transformation matrix.
    /// </summary>
    /// <param name="scaling">Scaling factor.</param>
    /// <param name="rotation">The rotation of the transformation.</param>
    /// <param name="translation">The translation factor of the transformation.</param>
    /// <param name="result">When the method completes, contains the created affine transformation matrix.</param>
    public static void AffineTransformation(float scaling, in Quaternion rotation, in Vector3 translation, out Matrix4 result)
    {
        result = Scaling(scaling) * RotationQuaternion(rotation) * Translation(translation);
    }

    /// <summary>
    /// Creates a 3D affine transformation matrix.
    /// </summary>
    /// <param name="scaling">Scaling factor.</param>
    /// <param name="rotation">The rotation of the transformation.</param>
    /// <param name="translation">The translation factor of the transformation.</param>
    /// <returns>The created affine transformation matrix.</returns>
    public static Matrix4 AffineTransformation(float scaling, Quaternion rotation, Vector3 translation)
    {
        AffineTransformation(scaling, rotation, translation, out var result);
        return result;
    }

    /// <summary>
    /// Creates a 3D affine transformation matrix.
    /// </summary>
    /// <param name="scaling">Scaling factor.</param>
    /// <param name="rotationCenter">The center of the rotation.</param>
    /// <param name="rotation">The rotation of the transformation.</param>
    /// <param name="translation">The translation factor of the transformation.</param>
    /// <param name="result">When the method completes, contains the created affine transformation matrix.</param>
    public static void AffineTransformation(float scaling, in Vector3 rotationCenter, in Quaternion rotation, in Vector3 translation, out Matrix4 result)
    {
        result = Scaling(scaling) * Translation(-rotationCenter) * RotationQuaternion(rotation) *
                 Translation(rotationCenter) * Translation(translation);
    }

    /// <summary>
    /// Creates a 3D affine transformation matrix.
    /// </summary>
    /// <param name="scaling">Scaling factor.</param>
    /// <param name="rotationCenter">The center of the rotation.</param>
    /// <param name="rotation">The rotation of the transformation.</param>
    /// <param name="translation">The translation factor of the transformation.</param>
    /// <returns>The created affine transformation matrix.</returns>
    public static Matrix4 AffineTransformation(float scaling, Vector3 rotationCenter, Quaternion rotation, Vector3 translation)
    {
        AffineTransformation(scaling, rotationCenter, rotation, translation, out var result);
        return result;
    }

    /// <summary>
    /// Creates a 2D affine transformation matrix.
    /// </summary>
    /// <param name="scaling">Scaling factor.</param>
    /// <param name="rotation">The rotation of the transformation.</param>
    /// <param name="translation">The translation factor of the transformation.</param>
    /// <param name="result">When the method completes, contains the created affine transformation matrix.</param>
    public static void AffineTransformation2D(float scaling, float rotation, in Vector2 translation, out Matrix4 result)
    {
        result = Scaling(scaling, scaling, 1.0f) * RotationZ(rotation) * Translation((Vector3)translation);
    }

    /// <summary>
    /// Creates a 2D affine transformation matrix.
    /// </summary>
    /// <param name="scaling">Scaling factor.</param>
    /// <param name="rotation">The rotation of the transformation.</param>
    /// <param name="translation">The translation factor of the transformation.</param>
    /// <returns>The created affine transformation matrix.</returns>
    public static Matrix4 AffineTransformation2D(float scaling, float rotation, Vector2 translation)
    {
        AffineTransformation2D(scaling, rotation, translation, out var result);
        return result;
    }

    /// <summary>
    /// Creates a 2D affine transformation matrix.
    /// </summary>
    /// <param name="scaling">Scaling factor.</param>
    /// <param name="rotationCenter">The center of the rotation.</param>
    /// <param name="rotation">The rotation of the transformation.</param>
    /// <param name="translation">The translation factor of the transformation.</param>
    /// <param name="result">When the method completes, contains the created affine transformation matrix.</param>
    public static void AffineTransformation2D(float scaling, in Vector2 rotationCenter, float rotation, in Vector2 translation, out Matrix4 result)
    {
        result = Scaling(scaling, scaling, 1.0f) * Translation((Vector3)(-rotationCenter)) * RotationZ(rotation) *
                 Translation((Vector3)rotationCenter) * Translation((Vector3)translation);
    }

    /// <summary>
    /// Creates a 2D affine transformation matrix.
    /// </summary>
    /// <param name="scaling">Scaling factor.</param>
    /// <param name="rotationCenter">The center of the rotation.</param>
    /// <param name="rotation">The rotation of the transformation.</param>
    /// <param name="translation">The translation factor of the transformation.</param>
    /// <returns>The created affine transformation matrix.</returns>
    public static Matrix4 AffineTransformation2D(float scaling, Vector2 rotationCenter, float rotation, Vector2 translation)
    {
        AffineTransformation2D(scaling, rotationCenter, rotation, translation, out var result);
        return result;
    }

    /// <summary>
    /// Creates a transformation matrix.
    /// </summary>
    /// <param name="scalingCenter">Center point of the scaling operation.</param>
    /// <param name="scalingRotation">Scaling rotation amount.</param>
    /// <param name="scaling">Scaling factor.</param>
    /// <param name="rotationCenter">The center of the rotation.</param>
    /// <param name="rotation">The rotation of the transformation.</param>
    /// <param name="translation">The translation of the transformation.</param>
    /// <param name="result">When the method completes, contains the created transformation matrix.</param>
    public static void Transformation(in Vector3 scalingCenter, in Quaternion scalingRotation, in Vector3 scaling, in Vector3 rotationCenter, in Quaternion rotation, in Vector3 translation, out Matrix4 result)
    {
        Matrix4 sr = RotationQuaternion(scalingRotation);

        result = Translation(-scalingCenter) * Transpose(sr) * Scaling(scaling) * sr * Translation(scalingCenter) * Translation(-rotationCenter) *
                 RotationQuaternion(rotation) * Translation(rotationCenter) * Translation(translation);
    }

    /// <summary>
    /// Creates a transformation matrix.
    /// </summary>
    /// <param name="scalingCenter">Center point of the scaling operation.</param>
    /// <param name="scalingRotation">Scaling rotation amount.</param>
    /// <param name="scaling">Scaling factor.</param>
    /// <param name="rotationCenter">The center of the rotation.</param>
    /// <param name="rotation">The rotation of the transformation.</param>
    /// <param name="translation">The translation factor of the transformation.</param>
    /// <returns>The created transformation matrix.</returns>
    public static Matrix4 Transformation(Vector3 scalingCenter, Quaternion scalingRotation, Vector3 scaling, Vector3 rotationCenter, Quaternion rotation, Vector3 translation)
    {
        Transformation(scalingCenter, scalingRotation, scaling, rotationCenter, rotation, translation, out var result);
        return result;
    }

    /// <summary>
    /// Creates a 2D transformation matrix.
    /// </summary>
    /// <param name="scalingCenter">Center point of the scaling operation.</param>
    /// <param name="scalingRotation">Scaling rotation amount.</param>
    /// <param name="scaling">Scaling factor.</param>
    /// <param name="rotationCenter">The center of the rotation.</param>
    /// <param name="rotation">The rotation of the transformation.</param>
    /// <param name="translation">The translation factor of the transformation.</param>
    /// <param name="result">When the method completes, contains the created transformation matrix.</param>
    public static void Transformation2D(in Vector2 scalingCenter, float scalingRotation, in Vector2 scaling, in Vector2 rotationCenter, float rotation, in Vector2 translation, out Matrix4 result)
    {
        result = Translation((Vector3)(-scalingCenter)) * RotationZ(-scalingRotation) * Scaling((Vector3)scaling) * RotationZ(scalingRotation) * Translation((Vector3)scalingCenter) *
                 Translation((Vector3)(-rotationCenter)) * RotationZ(rotation) * Translation((Vector3)rotationCenter) * Translation((Vector3)translation);

        result.M33 = 1f;
        result.M44 = 1f;
    }

    /// <summary>
    /// Creates a 2D transformation matrix.
    /// </summary>
    /// <param name="scalingCenter">Center point of the scaling operation.</param>
    /// <param name="scalingRotation">Scaling rotation amount.</param>
    /// <param name="scaling">Scaling factor.</param>
    /// <param name="rotationCenter">The center of the rotation.</param>
    /// <param name="rotation">The rotation of the transformation.</param>
    /// <param name="translation">The translation factor of the transformation.</param>
    /// <returns>The created transformation matrix.</returns>
    public static Matrix4 Transformation2D(Vector2 scalingCenter, float scalingRotation, Vector2 scaling, Vector2 rotationCenter, float rotation, Vector2 translation)
    {
        Transformation2D(scalingCenter, scalingRotation, scaling, rotationCenter, rotation, translation, out var result);
        return result;
    }

    readonly void ExternalSourceSizeCheck(int columns, int rows)
    {
        if (columns < 0) throw new ArgumentOutOfRangeException(nameof(columns), "The number of columns must not be negative.");
        if (rows < 0) throw new ArgumentOutOfRangeException(nameof(rows), "The number of rows must not be negative.");
        if (columns > 4) throw new ArgumentOutOfRangeException(nameof(columns), "The number of columns must be 4 or less.");
        if (rows > 4) throw new ArgumentOutOfRangeException(nameof(rows), "The number of rows must be 4 or less.");
    }

    // TODO: test
    /// <summary>
    /// Copies a flattened matrix to this instance.
    /// </summary>
    /// <param name="dataSource">The source matrix in flattened form.</param>
    /// <param name="columns">The number of columns.</param>
    /// <param name="rows">The number of rows.</param>
    public void CopyFrom(Span<float> dataSource, int columns, int rows)
    {
        ExternalSourceSizeCheck(columns, rows);

        var dest = MemUtil.AsFloatSpan(ref this);

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++) 
                dest[j] = dataSource[j];

            dest = dest[4..];
            dataSource = dataSource[rows..];
        }
    }

    // TODO: test
    /// <summary>
    /// Transposes a flattened matrix to this instance.
    /// </summary>
    /// <param name="dataSource">The source matrix in flattened form.</param>
    /// <param name="columns">The columns.</param>
    /// <param name="rows">The rows.</param>
    public void TransposeFrom(Span<float> dataSource, int columns, int rows)
    {
        ExternalSourceSizeCheck(columns, rows);

        var dest = MemUtil.AsFloatSpan(ref this);

        for (int i = 0; i < rows; i++)
        {
            int sourceIndex = i;
            for (int j = 0; j < columns; j++)
            {
                dest[j] = dataSource[sourceIndex];
                sourceIndex += rows;
            }

            dest = dest[4..];
            dataSource = dataSource[rows..];
        }
    }
        
    static ref MatrixDotnet UnsafeRefAsDotNet(in Matrix4 m) => ref Unsafe.As<Matrix4, MatrixDotnet>(ref Unsafe.AsRef(in m));
    static ref Matrix4 UnsafeRefFromDotNet(in MatrixDotnet m) => ref Unsafe.As<MatrixDotnet, Matrix4>(ref Unsafe.AsRef(in m));

    /// <summary>
    /// Adds two matrices.
    /// </summary>
    /// <param name="left">The first matrix to add.</param>
    /// <param name="right">The second matrix to add.</param>
    /// <returns>The sum of the two matrices.</returns>
    public static Matrix4 operator +(Matrix4 left, Matrix4 right)
    {
        Add(left, right, out var result);
        return result;
    }

    /// <summary>
    /// Assert a matrix (return it unchanged).
    /// </summary>
    /// <param name="value">The matrix to assert (unchange).</param>
    /// <returns>The asserted (unchanged) matrix.</returns>
    public static Matrix4 operator +(Matrix4 value) => value;

    /// <summary>
    /// Subtracts two matrices.
    /// </summary>
    /// <param name="left">The first matrix to subtract.</param>
    /// <param name="right">The second matrix to subtract.</param>
    /// <returns>The difference between the two matrices.</returns>
    public static Matrix4 operator -(Matrix4 left, Matrix4 right)
    {
        Subtract(left, right, out var result);
        return result;
    }

    /// <summary>
    /// Negates a matrix.
    /// </summary>
    /// <param name="value">The matrix to negate.</param>
    /// <returns>The negated matrix.</returns>
    public static Matrix4 operator -(Matrix4 value)
    {
        Negate(value, out var result);
        return result;
    }

    /// <summary>
    /// Scales a matrix by a given value.
    /// </summary>
    /// <param name="right">The matrix to scale.</param>
    /// <param name="left">The amount by which to scale.</param>
    /// <returns>The scaled matrix.</returns>
    public static Matrix4 operator *(float left, Matrix4 right)
    {
        Multiply(right, left, out var result);
        return result;
    }

    /// <summary>
    /// Scales a matrix by a given value.
    /// </summary>
    /// <param name="left">The matrix to scale.</param>
    /// <param name="right">The amount by which to scale.</param>
    /// <returns>The scaled matrix.</returns>
    public static Matrix4 operator *(Matrix4 left, float right)
    {
        Multiply(left, right, out var result);
        return result;
    }

    /// <summary>
    /// Multiplies two matrices.
    /// </summary>
    /// <param name="left">The first matrix to multiply.</param>
    /// <param name="right">The second matrix to multiply.</param>
    /// <returns>The product of the two matrices.</returns>
    public static Matrix4 operator *(Matrix4 left, Matrix4 right)
    {
        ref MatrixDotnet l = ref UnsafeRefAsDotNet(in left);
        ref MatrixDotnet r = ref UnsafeRefAsDotNet(in right);
        return UnsafeRefFromDotNet(LayoutIsRowMajor ? l * r : r * l);
    }

    /// <summary>
    /// Scales a matrix by a given value.
    /// </summary>
    /// <param name="left">The matrix to scale.</param>
    /// <param name="right">The amount by which to scale.</param>
    /// <returns>The scaled matrix.</returns>
    public static Matrix4 operator /(in Matrix4 left, float right)
    {
        Divide(left, right, out var result);
        return result;
    }

    /// <summary>
    /// Divides two matrices.
    /// </summary>
    /// <param name="left">The first matrix to divide.</param>
    /// <param name="right">The second matrix to divide.</param>
    /// <returns>The quotient of the two matrices.</returns>
    public static Matrix4 operator /(in Matrix4 left, in Matrix4 right)
    {
        Divide(left, right, out var result);
        return result;
    }

    /// <summary>
    /// Tests for equality between two objects.
    /// </summary>
    /// <param name="left">The first value to compare.</param>
    /// <param name="right">The second value to compare.</param>
    /// <returns><c>true</c> if <paramref name="left"/> has the same value as <paramref name="right"/>; otherwise, <c>false</c>.</returns>
    public static bool operator ==(Matrix4 left, Matrix4 right) => left.Equals(right);

    /// <summary>
    /// Tests for inequality between two objects.
    /// </summary>
    /// <param name="left">The first value to compare.</param>
    /// <param name="right">The second value to compare.</param>
    /// <returns><c>true</c> if <paramref name="left"/> has a different value than <paramref name="right"/>; otherwise, <c>false</c>.</returns>
    public static bool operator !=(Matrix4 left, Matrix4 right) => !left.Equals(right);

    /// <summary>
    /// Returns a <see cref="string"/> that represents this instance.
    /// </summary>
    /// <returns>
    /// A <see cref="string"/> that represents this instance.
    /// </returns>
    public override string ToString() =>
        string.Format(CultureInfo.CurrentCulture, "[M11:{0} M12:{1} M13:{2} M14:{3}] [M21:{4} M22:{5} M23:{6} M24:{7}] [M31:{8} M32:{9} M33:{10} M34:{11}] [M41:{12} M42:{13} M43:{14} M44:{15}]",
            M11, M12, M13, M14, M21, M22, M23, M24, M31, M32, M33, M34, M41, M42, M43, M44);

    /// <summary>
    /// Returns a <see cref="string"/> that represents this instance.
    /// </summary>
    /// <param name="format">The format.</param>
    /// <returns>
    /// A <see cref="string"/> that represents this instance.
    /// </returns>
    public string ToString(string? format)
    {
        if (format == null)
            return ToString();

        return string.Format(format, CultureInfo.CurrentCulture, "[M11:{0} M12:{1} M13:{2} M14:{3}] [M21:{4} M22:{5} M23:{6} M24:{7}] [M31:{8} M32:{9} M33:{10} M34:{11}] [M41:{12} M42:{13} M43:{14} M44:{15}]",
            M11.ToString(format, CultureInfo.CurrentCulture), M12.ToString(format, CultureInfo.CurrentCulture), M13.ToString(format, CultureInfo.CurrentCulture), M14.ToString(format, CultureInfo.CurrentCulture),
            M21.ToString(format, CultureInfo.CurrentCulture), M22.ToString(format, CultureInfo.CurrentCulture), M23.ToString(format, CultureInfo.CurrentCulture), M24.ToString(format, CultureInfo.CurrentCulture),
            M31.ToString(format, CultureInfo.CurrentCulture), M32.ToString(format, CultureInfo.CurrentCulture), M33.ToString(format, CultureInfo.CurrentCulture), M34.ToString(format, CultureInfo.CurrentCulture),
            M41.ToString(format, CultureInfo.CurrentCulture), M42.ToString(format, CultureInfo.CurrentCulture), M43.ToString(format, CultureInfo.CurrentCulture), M44.ToString(format, CultureInfo.CurrentCulture));
    }

    /// <summary>
    /// Returns a <see cref="string"/> that represents this instance.
    /// </summary>
    /// <param name="formatProvider">The format provider.</param>
    /// <returns>
    /// A <see cref="string"/> that represents this instance.
    /// </returns>
    public string ToString(IFormatProvider? formatProvider) =>
        string.Format(formatProvider, "[M11:{0} M12:{1} M13:{2} M14:{3}] [M21:{4} M22:{5} M23:{6} M24:{7}] [M31:{8} M32:{9} M33:{10} M34:{11}] [M41:{12} M42:{13} M43:{14} M44:{15}]",
            M11.ToString(formatProvider), M12.ToString(formatProvider), M13.ToString(formatProvider), M14.ToString(formatProvider),
            M21.ToString(formatProvider), M22.ToString(formatProvider), M23.ToString(formatProvider), M24.ToString(formatProvider),
            M31.ToString(formatProvider), M32.ToString(formatProvider), M33.ToString(formatProvider), M34.ToString(formatProvider),
            M41.ToString(formatProvider), M42.ToString(formatProvider), M43.ToString(formatProvider), M44.ToString(formatProvider));

    /// <summary>
    /// Returns a <see cref="string"/> that represents this instance.
    /// </summary>
    /// <param name="format">The format.</param>
    /// <param name="formatProvider">The format provider.</param>
    /// <returns>
    /// A <see cref="string"/> that represents this instance.
    /// </returns>
    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        if (format == null)
            return ToString(formatProvider);

        return string.Format(format, formatProvider, "[M11:{0} M12:{1} M13:{2} M14:{3}] [M21:{4} M22:{5} M23:{6} M24:{7}] [M31:{8} M32:{9} M33:{10} M34:{11}] [M41:{12} M42:{13} M43:{14} M44:{15}]",
            M11.ToString(format, formatProvider), M12.ToString(format, formatProvider), M13.ToString(format, formatProvider), M14.ToString(format, formatProvider),
            M21.ToString(format, formatProvider), M22.ToString(format, formatProvider), M23.ToString(format, formatProvider), M24.ToString(format, formatProvider),
            M31.ToString(format, formatProvider), M32.ToString(format, formatProvider), M33.ToString(format, formatProvider), M34.ToString(format, formatProvider),
            M41.ToString(format, formatProvider), M42.ToString(format, formatProvider), M43.ToString(format, formatProvider), M44.ToString(format, formatProvider));
    }

    /// <summary>
    /// Returns a hash code for this instance.
    /// </summary>
    /// <returns>
    /// A hash code for this instance, suitable for use in hashing algorithms and data structures like a hash table.
    /// </returns>
    public readonly override int GetHashCode() =>
        M11.GetHashCode() + M12.GetHashCode() + M13.GetHashCode() + M14.GetHashCode() +
        M21.GetHashCode() + M22.GetHashCode() + M23.GetHashCode() + M24.GetHashCode() +
        M31.GetHashCode() + M32.GetHashCode() + M33.GetHashCode() + M34.GetHashCode() +
        M41.GetHashCode() + M42.GetHashCode() + M43.GetHashCode() + M44.GetHashCode();

    /// <summary>
    /// Determines whether the specified <see cref="Matrix4"/> is equal to this instance.
    /// </summary>
    /// <param name="other">The <see cref="Matrix4"/> to compare with this instance.</param>
    /// <returns>
    /// <c>true</c> if the specified <see cref="Matrix4"/> is equal to this instance; otherwise, <c>false</c>.
    /// </returns>
    public readonly bool Equals(Matrix4 other) =>
        (MathF.Abs(other.M11 - M11) < MathUtil.ZeroTolerance &&
         MathF.Abs(other.M12 - M12) < MathUtil.ZeroTolerance &&
         MathF.Abs(other.M13 - M13) < MathUtil.ZeroTolerance &&
         MathF.Abs(other.M14 - M14) < MathUtil.ZeroTolerance &&

         MathF.Abs(other.M21 - M21) < MathUtil.ZeroTolerance &&
         MathF.Abs(other.M22 - M22) < MathUtil.ZeroTolerance &&
         MathF.Abs(other.M23 - M23) < MathUtil.ZeroTolerance &&
         MathF.Abs(other.M24 - M24) < MathUtil.ZeroTolerance &&

         MathF.Abs(other.M31 - M31) < MathUtil.ZeroTolerance &&
         MathF.Abs(other.M32 - M32) < MathUtil.ZeroTolerance &&
         MathF.Abs(other.M33 - M33) < MathUtil.ZeroTolerance &&
         MathF.Abs(other.M34 - M34) < MathUtil.ZeroTolerance &&

         MathF.Abs(other.M41 - M41) < MathUtil.ZeroTolerance &&
         MathF.Abs(other.M42 - M42) < MathUtil.ZeroTolerance &&
         MathF.Abs(other.M43 - M43) < MathUtil.ZeroTolerance &&
         MathF.Abs(other.M44 - M44) < MathUtil.ZeroTolerance);

    /// <summary>
    /// Determines whether the specified <see cref="object"/> is equal to this instance.
    /// </summary>
    /// <param name="value">The <see cref="object"/> to compare with this instance.</param>
    /// <returns>
    /// <c>true</c> if the specified <see cref="object"/> is equal to this instance; otherwise, <c>false</c>.
    /// </returns>
    public readonly override bool Equals(object? value) => value is Matrix4 matrix && Equals(matrix);
}