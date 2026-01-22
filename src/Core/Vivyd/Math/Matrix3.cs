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
/// Represents a 3x3 mathematical matrix.
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct Matrix3 : IEquatable<Matrix3>, IFormattable
{
    /// <summary> Are matrices row or column major </summary>
    /// <remarks>
    /// .NET's <see cref="System.Numerics.Matrix4x4"/> is row major.
    /// </remarks>
    public const bool LayoutIsRowMajor = false;

    /// <summary>
    /// A <see cref="Matrix3"/> with all of its components set to zero.
    /// </summary>
    public static readonly Matrix3 Zero;

    /// <summary>
    /// The identity <see cref="Matrix3"/>.
    /// </summary>
    public static readonly Matrix3 Identity = new() { M11 = 1.0f, M22 = 1.0f, M33 = 1.0f };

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
    /// Initializes a new instance of the <see cref="Matrix3"/> struct.
    /// </summary>
    /// <param name="value">The value that will be assigned to all components.</param>
    public Matrix3(float value)
    {
        M11 = M21 = M31 =
            M12 = M22 = M32 =
                M13 = M23 = M33 = value;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Matrix3"/> struct.
    /// </summary>
    /// <param name="M11">The value to assign at row 1 column 1 of the matrix.</param>
    /// <param name="M12">The value to assign at row 1 column 2 of the matrix.</param>
    /// <param name="M13">The value to assign at row 1 column 3 of the matrix.</param>
    /// <param name="M21">The value to assign at row 2 column 1 of the matrix.</param>
    /// <param name="M22">The value to assign at row 2 column 2 of the matrix.</param>
    /// <param name="M23">The value to assign at row 2 column 3 of the matrix.</param>
    /// <param name="M31">The value to assign at row 3 column 1 of the matrix.</param>
    /// <param name="M32">The value to assign at row 3 column 2 of the matrix.</param>
    /// <param name="M33">The value to assign at row 3 column 3 of the matrix.</param>
    public Matrix3(float M11, float M12, float M13,
        float M21, float M22, float M23,
        float M31, float M32, float M33)
    {
        this.M11 = M11; this.M12 = M12; this.M13 = M13;
        this.M21 = M21; this.M22 = M22; this.M23 = M23;
        this.M31 = M31; this.M32 = M32; this.M33 = M33;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Matrix3"/> struct.
    /// </summary>
    /// <param name="values">The values to assign to the components of the matrix. This must be an array with exactly 16 elements.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="values"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="values"/> contains more or less than sixteen elements.</exception>
    public Matrix3(float[] values) : this((Span<float>)values)
    { }

    /// <summary>
    /// Initializes a new instance of the <see cref="Matrix3"/> struct.
    /// </summary>
    /// <param name="values">The values to assign to the components of the matrix. This must be a span with exactly 16 elements.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="values"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="values"/> contains more or less than 16 elements.</exception>
    public Matrix3(Span<float> values)
    {
        if (values == null)
            throw new ArgumentNullException(nameof(values));
        if (values.Length != 9)
            throw new ArgumentOutOfRangeException(nameof(values), "There must be exactly 9 input values for Matrix3.");

        M11 = values[0];
        M12 = values[1];
        M13 = values[2];

        M21 = values[3];
        M22 = values[4];
        M23 = values[5];

        M31 = values[6];
        M32 = values[7];
        M33 = values[8];
    }

    /// <summary>
    /// Gets or sets the first row in the matrix; that is M11, M12, and M13.
    /// </summary>
    public Vector3 Row1
    {
        readonly get => new(M11, M12, M13);
        set { M11 = value.X; M12 = value.Y; M13 = value.Z; }
    }

    /// <summary>
    /// Gets or sets the second row in the matrix; that is M21, M22, and M23.
    /// </summary>
    public Vector3 Row2
    {
        readonly get => new(M21, M22, M23);
        set { M21 = value.X; M22 = value.Y; M23 = value.Z; }
    }

    /// <summary>
    /// Gets or sets the third row in the matrix; that is M31, M32, and M33.
    /// </summary>
    public Vector3 Row3
    {
        readonly get => new(M31, M32, M33);
        set { M31 = value.X; M32 = value.Y; M33 = value.Z; }
    }

    /// <summary>
    /// Gets or sets the first column in the matrix; that is M11, M21, and M31.
    /// </summary>
    public Vector3 Column1
    {
        readonly get => new(M11, M21, M31);
        set { M11 = value.X; M21 = value.Y; M31 = value.Z; }
    }

    /// <summary>
    /// Gets or sets the second column in the matrix; that is M12, M22, and M32.
    /// </summary>
    public Vector3 Column2
    {
        readonly get => new(M12, M22, M32);
        set { M12 = value.X; M22 = value.Y; M32 = value.Z; }
    }

    /// <summary>
    /// Gets or sets the third column in the matrix; that is M13, M23, and M33.
    /// </summary>
    public Vector3 Column3
    {
        readonly get => new(M13, M23, M33);
        set { M13 = value.X; M23 = value.Y; M33 = value.Z; }
    }

    /// <summary>
    /// Gets or sets the translation of the matrix; that is M31, and M32.
    /// </summary>
    public Vector2 TranslationVector
    {
        readonly get => new(M31, M32);
        set { M31 = value.X; M32 = value.Y; }
    }

    /// <summary>
    /// Gets or sets the scale of the matrix; that is M11, and M22.
    /// </summary>
    /// <remarks>This property does not do any computation and will return a correct scale vector only if the matrix is a scale matrix.</remarks>
    public Vector2 ScaleVector
    {
        readonly get => new(M11, M22);
        set { M11 = value.X; M22 = value.Y; }
    }

    /// <summary>
    /// Gets or sets the up <see cref="Vector3"/> of the matrix; that is M21, and M22.
    /// </summary>
    public Vector2 Up
    {
        readonly get => new(M21, M22);
        set { M21 = value.X; M22 = value.Y; }
    }

    /// <summary>
    /// Gets or sets the down <see cref="Vector3"/> of the matrix; that is -M21, and -M22.
    /// </summary>
    public Vector2 Down
    {
        readonly get => new(-M21, -M22);
        set { M21 = -value.X; M22 = -value.Y; }
    }

    /// <summary>
    /// Gets or sets the right <see cref="Vector3"/> of the matrix; that is M11, and M12.
    /// </summary>
    public Vector2 Right
    {
        readonly get => new(M11, M12);
        set { M11 = value.X; M12 = value.Y; }
    }

    /// <summary>
    /// Gets or sets the left <see cref="Vector3"/> of the matrix; that is -M11, and -M12.
    /// </summary>
    public Vector2 Left
    {
        readonly get => new(-M11, -M12);
        set { M11 = -value.X; M12 = -value.Y; }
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
                3 => M21,
                4 => M22,
                5 => M23,
                6 => M31,
                7 => M32,
                8 => M33,
                _ => throw new ArgumentOutOfRangeException(nameof(index),
                    "Indices for Matrix run from 0 to 8, inclusive.")
            };

        set
        {
            switch (index)
            {
                case 0: M11 = value; break;
                case 1: M12 = value; break;
                case 2: M13 = value; break;
                case 3: M21 = value; break;
                case 4: M22 = value; break;
                case 5: M23 = value; break;
                case 6: M31 = value; break;
                case 7: M32 = value; break;
                case 8: M33 = value; break;
                default: throw new ArgumentOutOfRangeException(nameof(index), "Indices for Matrix run from 0 to 8, inclusive.");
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
            if (row is < 0 or > 2)
                throw new ArgumentOutOfRangeException(nameof(row), "Rows and columns for matrices run from 0 to 2, inclusive.");
            if (column is < 0 or > 2)
                throw new ArgumentOutOfRangeException(nameof(column), "Rows and columns for matrices run from 0 to 2, inclusive.");

            return this[(row * 3) + column];
        }

        set
        {
            if (row is < 0 or > 2)
                throw new ArgumentOutOfRangeException(nameof(row), "Rows and columns for matrices run from 0 to 2, inclusive.");
            if (column is < 0 or > 2)
                throw new ArgumentOutOfRangeException(nameof(column), "Rows and columns for matrices run from 0 to 2, inclusive.");

            this[(row * 3) + column] = value;
        }
    }

    /// <summary>
    /// The determinant of the matrix.
    /// </summary>
    public readonly float Determinant =>
        M11 * (M22 * M33 - M32 * M23) -
        M12 * (M21 * M33 - M23 * M31) +
        M13 * (M21 * M32 - M22 * M31);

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
        temp = M32; M32 = M23; M23 = temp;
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
    public readonly void DecomposeQR(out Matrix3 Q, out Matrix3 R)
    {
        Matrix3 temp = this;
        temp.Transpose();
        Orthonormalize(temp, out Q);
        Q.Transpose();

        R = new()
        {
            M11 = Vector3.Dot(Q.Column1, Column1),
            M12 = Vector3.Dot(Q.Column1, Column2),
            M13 = Vector3.Dot(Q.Column1, Column3),
            M22 = Vector3.Dot(Q.Column2, Column2),
            M23 = Vector3.Dot(Q.Column2, Column3),
            M33 = Vector3.Dot(Q.Column3, Column3),
        };
    }

    /// <summary>
    /// Decomposes a matrix into a lower triangular matrix L and an orthonormalized matrix Q.
    /// </summary>
    /// <param name="L">When the method completes, contains the lower triangular matrix of the decomposition.</param>
    /// <param name="Q">When the method completes, contains the orthonormalized matrix of the decomposition.</param>
    public readonly void DecomposeLQ(out Matrix3 L, out Matrix3 Q)
    {
        Orthonormalize(this, out Q);

        L = new Matrix3
        {
            M11 = Vector3.Dot(Q.Row1, Row1),
            M21 = Vector3.Dot(Q.Row1, Row2),
            M22 = Vector3.Dot(Q.Row2, Row2),
            M31 = Vector3.Dot(Q.Row1, Row3),
            M32 = Vector3.Dot(Q.Row2, Row3),
            M33 = Vector3.Dot(Q.Row3, Row3),
        };
    }

    /// <summary>
    /// Decomposes a rotation matrix into the raw rotation
    /// </summary>
    /// <returns>The rotation.</returns>
    public readonly float Decompose() => MathF.Asin(M12);

    /// <summary>
    /// Decomposes a matrix into a scale, rotation, and translation.
    /// </summary>
    /// <param name="scale">When the method completes, contains the scaling component of the decomposed matrix.</param>
    /// <param name="translation">When the method completes, contains the translation component of the decomposed matrix.</param>
    /// <returns><c>true</c> if a rotation exist for this matrix, <c>false</c> otherwise.</returns>
    /// <remarks>This method is designed to decompose an SRT transformation matrix only.</remarks>
    public readonly bool Decompose(out Vector2 scale, out Vector2 translation)
    {
        //Source: Unknown
        //References: http://www.gamedev.net/community/forums/topic.asp?topic_id=441695

        //Get the translation.
        translation = TranslationVector;

        //Scaling is the length of the rows.
        scale.X = MathF.Sqrt((M11 * M11) + (M12 * M12));
        scale.Y = MathF.Sqrt((M21 * M21) + (M22 * M22));

        //If any of the scaling factors are zero, then the rotation matrix can not exist.
        return !(MathF.Abs(scale.X) < MathUtil.ZeroTolerance) && !(MathF.Abs(scale.Y) < MathUtil.ZeroTolerance);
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
    public readonly bool Decompose(out Vector2 scale, out Quaternion rotation, out Vector2 translation)
    {
        Decompose(out scale, out translation);
        Quaternion.RotationZ(Decompose(), out rotation);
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
        if (firstRow > 2)
            throw new ArgumentOutOfRangeException(nameof(firstRow), "The parameter firstRow must be less than or equal to 2.");
        if (secondRow < 0)
            throw new ArgumentOutOfRangeException(nameof(secondRow), "The parameter secondRow must be greater than or equal to zero.");
        if (secondRow > 2)
            throw new ArgumentOutOfRangeException(nameof(secondRow), "The parameter secondRow must be less than or equal to 2.");

        if (firstRow == secondRow)
            return;

        float temp0 = this[secondRow, 0];
        float temp1 = this[secondRow, 1];
        float temp2 = this[secondRow, 2];

        this[secondRow, 0] = this[firstRow, 0];
        this[secondRow, 1] = this[firstRow, 1];
        this[secondRow, 2] = this[firstRow, 2];

        this[firstRow, 0] = temp0;
        this[firstRow, 1] = temp1;
        this[firstRow, 2] = temp2;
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
        if (firstColumn > 2)
            throw new ArgumentOutOfRangeException(nameof(firstColumn), "The parameter firstColumn must be less than or equal to 2.");
        if (secondColumn < 0)
            throw new ArgumentOutOfRangeException(nameof(secondColumn), "The parameter secondColumn must be greater than or equal to zero.");
        if (secondColumn > 2)
            throw new ArgumentOutOfRangeException(nameof(secondColumn), "The parameter secondColumn must be less than or equal to 2.");

        if (firstColumn == secondColumn)
            return;

        float temp0 = this[0, secondColumn];
        float temp1 = this[1, secondColumn];
        float temp2 = this[2, secondColumn];

        this[0, secondColumn] = this[0, firstColumn];
        this[1, secondColumn] = this[1, firstColumn];
        this[2, secondColumn] = this[2, firstColumn];

        this[0, firstColumn] = temp0;
        this[1, firstColumn] = temp1;
        this[2, firstColumn] = temp2;
    }

    /// <summary>
    /// Creates an array containing the elements of the matrix.
    /// </summary>
    /// <returns>A sixteen-element array containing the components of the matrix.</returns>
    public readonly float[] ToArray() => new[] { M11, M12, M13, M21, M22, M23, M31, M32, M33 };

    /// <summary>
    /// Determines the sum of two matrices.
    /// </summary>
    /// <param name="left">The first matrix to add.</param>
    /// <param name="right">The second matrix to add.</param>
    /// <param name="result">When the method completes, contains the sum of the two matrices.</param>
    public static void Add(in Matrix3 left, in Matrix3 right, out Matrix3 result)
    {
        result.M11 = left.M11 + right.M11;
        result.M21 = left.M21 + right.M21;
        result.M31 = left.M31 + right.M31;
        result.M12 = left.M12 + right.M12;
        result.M22 = left.M22 + right.M22;
        result.M32 = left.M32 + right.M32;
        result.M13 = left.M13 + right.M13;
        result.M23 = left.M23 + right.M23;
        result.M33 = left.M33 + right.M33;
    }

    /// <summary>
    /// Determines the sum of two matrices.
    /// </summary>
    /// <param name="left">The first matrix to add.</param>
    /// <param name="right">The second matrix to add.</param>
    /// <returns>The sum of the two matrices.</returns>
    public static Matrix3 Add(Matrix3 left, Matrix3 right)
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
    public static void Subtract(in Matrix3 left, in Matrix3 right, out Matrix3 result)
    {
        result.M11 = left.M11 - right.M11;
        result.M21 = left.M21 - right.M21;
        result.M31 = left.M31 - right.M31;
        result.M12 = left.M12 - right.M12;
        result.M22 = left.M22 - right.M22;
        result.M32 = left.M32 - right.M32;
        result.M13 = left.M13 - right.M13;
        result.M23 = left.M23 - right.M23;
        result.M33 = left.M33 - right.M33;
    }

    /// <summary>
    /// Determines the difference between two matrices.
    /// </summary>
    /// <param name="left">The first matrix to subtract.</param>
    /// <param name="right">The second matrix to subtract.</param>
    /// <returns>The difference between the two matrices.</returns>
    public static Matrix3 Subtract(Matrix3 left, Matrix3 right)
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
    public static void Multiply(in Matrix3 left, float right, out Matrix3 result)
    {
        result.M11 = left.M11 * right;
        result.M21 = left.M21 * right;
        result.M31 = left.M31 * right;
        result.M12 = left.M12 * right;
        result.M22 = left.M22 * right;
        result.M32 = left.M32 * right;
        result.M13 = left.M13 * right;
        result.M23 = left.M23 * right;
        result.M33 = left.M33 * right;
    }

    /// <summary>
    /// Scales a matrix by the given value.
    /// </summary>
    /// <param name="left">The matrix to scale.</param>
    /// <param name="right">The amount by which to scale.</param>
    /// <returns>The scaled matrix.</returns>
    public static Matrix3 Multiply(Matrix3 left, float right)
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
    public static void Multiply(in Matrix3 left, in Matrix3 right, out Matrix3 result)
    {
        result.M11 = left.M11 * right.M11 + left.M12 * right.M21 + left.M13 * right.M31;
        result.M12 = left.M11 * right.M12 + left.M12 * right.M22 + left.M13 * right.M32;
        result.M13 = left.M11 * right.M13 + left.M12 * right.M23 + left.M13 * right.M33;

        result.M21 = left.M21 * right.M11 + left.M22 * right.M21 + left.M23 * right.M31;
        result.M22 = left.M21 * right.M12 + left.M22 * right.M22 + left.M23 * right.M32;
        result.M23 = left.M21 * right.M13 + left.M22 * right.M23 + left.M23 * right.M33;

        result.M31 = left.M31 * right.M11 + left.M32 * right.M21 + left.M33 * right.M31;
        result.M32 = left.M31 * right.M12 + left.M32 * right.M22 + left.M33 * right.M32;
        result.M33 = left.M31 * right.M13 + left.M32 * right.M23 + left.M33 * right.M33;
    }

    /// <summary>
    /// Determines the product of two matrices, equivalent to the '*' operator.
    /// </summary>
    /// <param name="left">The first matrix to multiply.</param>
    /// <param name="right">The second matrix to multiply.</param>
    /// <returns>The product of the two matrices.</returns>
    public static Matrix3 Multiply(in Matrix3 left, in Matrix3 right) => left * right;

    /// <summary>
    /// Scales a matrix by the inverse of the given value.
    /// </summary>
    /// <param name="left">The matrix to scale.</param>
    /// <param name="right">The amount by which to scale.</param>
    /// <param name="result">When the method completes, contains the scaled matrix.</param>
    public static void Divide(in Matrix3 left, float right, out Matrix3 result)
    {
        float inv = 1.0f / right;

        result.M11 = left.M11 * inv;
        result.M21 = left.M21 * inv;
        result.M31 = left.M31 * inv;
        result.M12 = left.M12 * inv;
        result.M22 = left.M22 * inv;
        result.M32 = left.M32 * inv;
        result.M13 = left.M13 * inv;
        result.M23 = left.M23 * inv;
        result.M33 = left.M33 * inv;
    }

    /// <summary>
    /// Scales a matrix by the given value.
    /// </summary>
    /// <param name="left">The matrix to scale.</param>
    /// <param name="right">The amount by which to scale.</param>
    /// <returns>The scaled matrix.</returns>
    public static Matrix3 Divide(Matrix3 left, float right)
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
    public static void Divide(in Matrix3 left, in Matrix3 right, out Matrix3 result)
    {
        result.M11 = left.M11 / right.M11;
        result.M21 = left.M21 / right.M21;
        result.M31 = left.M31 / right.M31;
        result.M12 = left.M12 / right.M12;
        result.M22 = left.M22 / right.M22;
        result.M32 = left.M32 / right.M32;
        result.M13 = left.M13 / right.M13;
        result.M23 = left.M23 / right.M23;
        result.M33 = left.M33 / right.M33;
    }

    /// <summary>
    /// Determines the quotient of two matrices.
    /// </summary>
    /// <param name="left">The first matrix to divide.</param>
    /// <param name="right">The second matrix to divide.</param>
    /// <returns>The quotient of the two matrices.</returns>
    public static Matrix3 Divide(Matrix3 left, Matrix3 right)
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
    public static void Pow(in Matrix3 value, int exponent, out Matrix3 result)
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

        Matrix3 identity = Identity;
        Matrix3 temp = value;

        while (true)
        {
            if ((exponent & 1) != 0)
                identity *= temp;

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
    public static Matrix3 Pow(Matrix3 value, int exponent)
    {
        Pow(value, exponent, out var result);
        return result;
    }

    /// <summary>
    /// Negates a matrix.
    /// </summary>
    /// <param name="value">The matrix to be negated.</param>
    /// <param name="result">When the method completes, contains the negated matrix.</param>
    public static void Negate(in Matrix3 value, out Matrix3 result)
    {
        result.M11 = -value.M11;
        result.M21 = -value.M21;
        result.M31 = -value.M31;
        result.M12 = -value.M12;
        result.M22 = -value.M22;
        result.M32 = -value.M32;
        result.M13 = -value.M13;
        result.M23 = -value.M23;
        result.M33 = -value.M33;
    }

    /// <summary>
    /// Negates a matrix.
    /// </summary>
    /// <param name="value">The matrix to be negated.</param>
    /// <returns>The negated matrix.</returns>
    public static Matrix3 Negate(Matrix3 value)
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
    public static void Lerp(in Matrix3 start, in Matrix3 end, float amount, out Matrix3 result)
    {
        result.M11 = start.M11 + ((end.M11 - start.M11) * amount);
        result.M21 = start.M21 + ((end.M21 - start.M21) * amount);
        result.M31 = start.M31 + ((end.M31 - start.M31) * amount);
        result.M12 = start.M12 + ((end.M12 - start.M12) * amount);
        result.M22 = start.M22 + ((end.M22 - start.M22) * amount);
        result.M32 = start.M32 + ((end.M32 - start.M32) * amount);
        result.M13 = start.M13 + ((end.M13 - start.M13) * amount);
        result.M23 = start.M23 + ((end.M23 - start.M23) * amount);
        result.M33 = start.M33 + ((end.M33 - start.M33) * amount);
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
    public static Matrix3 Lerp(Matrix3 start, Matrix3 end, float amount)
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
    public static void SmoothStep(in Matrix3 start, in Matrix3 end, float amount, out Matrix3 result)
    {
        amount = (amount > 1.0f) ? 1.0f : ((amount < 0.0f) ? 0.0f : amount);
        amount = (amount * amount) * (3.0f - (2.0f * amount));

        result.M11 = start.M11 + ((end.M11 - start.M11) * amount);
        result.M21 = start.M21 + ((end.M21 - start.M21) * amount);
        result.M31 = start.M31 + ((end.M31 - start.M31) * amount);
        result.M12 = start.M12 + ((end.M12 - start.M12) * amount);
        result.M22 = start.M22 + ((end.M22 - start.M22) * amount);
        result.M32 = start.M32 + ((end.M32 - start.M32) * amount);
        result.M13 = start.M13 + ((end.M13 - start.M13) * amount);
        result.M23 = start.M23 + ((end.M23 - start.M23) * amount);
        result.M33 = start.M33 + ((end.M33 - start.M33) * amount);
    }

    /// <summary>
    /// Performs a cubic interpolation between two matrices.
    /// </summary>
    /// <param name="start">Start matrix.</param>
    /// <param name="end">End matrix.</param>
    /// <param name="amount">Value between 0 and 1 indicating the weight of <paramref name="end"/>.</param>
    /// <returns>The cubic interpolation of the two matrices.</returns>
    public static Matrix3 SmoothStep(Matrix3 start, Matrix3 end, float amount)
    {
        SmoothStep(start, end, amount, out var result);
        return result;
    }

    /// <summary>
    /// Calculates the transpose of the specified matrix.
    /// </summary>
    /// <param name="value">The matrix whose transpose is to be calculated.</param>
    /// <param name="result">When the method completes, contains the transpose of the specified matrix.</param>
    public static void Transpose(in Matrix3 value, out Matrix3 result)
    {
        result = new Matrix3(
            value.M11,
            value.M21,
            value.M31,
            value.M12,
            value.M22,
            value.M32,
            value.M13,
            value.M23,
            value.M33);
    }

    /// <summary>
    /// Calculates the transpose of the specified matrix.
    /// </summary>
    /// <param name="value">The matrix whose transpose is to be calculated.</param>
    /// <returns>The transpose of the specified matrix.</returns>
    public static Matrix3 Transpose(Matrix3 value)
    {
        value.Transpose();
        return value;
    }

    /// <summary>
    /// Calculates the inverse of the specified matrix.
    /// </summary>
    /// <param name="value">The matrix whose inverse is to be calculated.</param>
    /// <param name="result">When the method completes, contains the inverse of the specified matrix.</param>
    public static void Invert(in Matrix3 value, out Matrix3 result)
    {
        Matrix3 ret;

        float invdet = 1 / value.Determinant;

        ret.M11 = (value.M22 * value.M33 - value.M32 * value.M23) * invdet;
        ret.M12 = (value.M13 * value.M32 - value.M12 * value.M33) * invdet;
        ret.M13 = (value.M12 * value.M23 - value.M13 * value.M22) * invdet;
        ret.M21 = (value.M23 * value.M31 - value.M21 * value.M33) * invdet;
        ret.M22 = (value.M11 * value.M33 - value.M13 * value.M31) * invdet;
        ret.M23 = (value.M21 * value.M13 - value.M11 * value.M23) * invdet;
        ret.M31 = (value.M21 * value.M32 - value.M31 * value.M22) * invdet;
        ret.M32 = (value.M31 * value.M12 - value.M11 * value.M32) * invdet;
        ret.M33 = (value.M11 * value.M22 - value.M21 * value.M12) * invdet;

        result = ret;
    }

    /// <summary>
    /// Calculates the inverse of the specified matrix.
    /// </summary>
    /// <param name="value">The matrix whose inverse is to be calculated.</param>
    /// <returns>The inverse of the specified matrix.</returns>
    public static Matrix3 Invert(Matrix3 value)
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
    public static void Orthogonalize(in Matrix3 value, out Matrix3 result)
    {
        //Uses the modified Gram-Schmidt process.
        //q1 = m1
        //q2 = m2 - ((q1 ⋅ m2) / (q1 ⋅ q1)) * q1
        //q3 = m3 - ((q1 ⋅ m3) / (q1 ⋅ q1)) * q1 - ((q2 ⋅ m3) / (q2 ⋅ q2)) * q2

        result = value;

        //By separating the above algorithm into multiple lines, we actually increase accuracy.
        var row1 = result.Row1;
        var row2 = result.Row2;
        var row3 = result.Row3;

        row2 -= (Vector3.Dot(row1, row2) / Vector3.Dot(row1, row1)) * row1;

        row3 -= (Vector3.Dot(row1, row3) / Vector3.Dot(row1, row1)) * row1;
        row3 -= (Vector3.Dot(row2, row3) / Vector3.Dot(row2, row2)) * row2;

        result.Row2 = row2;
        result.Row3 = row3;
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
    public static Matrix3 Orthogonalize(Matrix3 value)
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
    public static void Orthonormalize(in Matrix3 value, out Matrix3 result)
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

        row1.Normalize();

        row2 -= Vector3.Dot(row1, row2) * row1;
        row2.Normalize();

        row3 -= Vector3.Dot(row1, row3) * row1;
        row3 -= Vector3.Dot(row2, row3) * row2;
        row3.Normalize();

        result = default;
        result.Row1 = row1;
        result.Row2 = row2;
        result.Row3 = row3;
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
    public static Matrix3 Orthonormalize(Matrix3 value)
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
    public static void UpperTriangularForm(in Matrix3 value, out Matrix3 result)
    {
        //Adapted from the row echelon code.
        result = value;
        int lead = 0;
        int rowcount = 3;
        int columncount = 3;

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
    public static Matrix3 UpperTriangularForm(Matrix3 value)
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
    public static void LowerTriangularForm(in Matrix3 value, out Matrix3 result)
    {
        //Adapted from the row echelon code.
        Matrix3 temp = value;
        Transpose(temp, out result);

        int lead = 0;
        int rowcount = 3;
        int columncount = 3;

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
    public static Matrix3 LowerTriangularForm(Matrix3 value)
    {
        LowerTriangularForm(value, out var result);
        return result;
    }

    /// <summary>
    /// Brings the matrix into row echelon form using elementary row operations;
    /// </summary>
    /// <param name="value">The matrix to put into row echelon form.</param>
    /// <param name="result">When the method completes, contains the row echelon form of the matrix.</param>
    public static void RowEchelonForm(in Matrix3 value, out Matrix3 result)
    {
        //Source: Wikipedia pseudo code
        //Reference: http://en.wikipedia.org/wiki/Row_echelon_form#Pseudocode

        result = value;
        int lead = 0;
        int rowcount = 3;
        int columncount = 3;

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
    public static Matrix3 RowEchelonForm(Matrix3 value)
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
    public static void ReducedRowEchelonForm(in Matrix3 value, in Vector3 augment, out Matrix3 result, out Vector3 augmentResult)
    {
        //Source: http://rosettacode.org
        //Reference: http://rosettacode.org/wiki/Reduced_row_echelon_form

        float[,] matrix = new float[3, 4];

        matrix[0, 0] = value[0, 0];
        matrix[0, 1] = value[0, 1];
        matrix[0, 2] = value[0, 2];
        matrix[0, 3] = augment[0];

        matrix[1, 0] = value[1, 0];
        matrix[1, 1] = value[1, 1];
        matrix[1, 2] = value[1, 2];
        matrix[1, 3] = augment[1];

        matrix[2, 0] = value[2, 0];
        matrix[2, 1] = value[2, 1];
        matrix[2, 2] = value[2, 2];
        matrix[2, 3] = augment[2];

        int lead = 0;
        int rowcount = 3;
        int columncount = 4;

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

        result.M21 = matrix[1, 0];
        result.M22 = matrix[1, 1];
        result.M23 = matrix[1, 2];

        result.M31 = matrix[2, 0];
        result.M32 = matrix[2, 1];
        result.M33 = matrix[2, 2];

        augmentResult.X = matrix[0, 4];
        augmentResult.Y = matrix[1, 4];
        augmentResult.Z = matrix[2, 4];
    }

    /// <summary>
    /// Creates a left-handed, orthographic projection matrix.
    /// </summary>
    /// <param name="width">Width of the viewing volume.</param>
    /// <param name="height">Height of the viewing volume.</param>
    /// <param name="znear">Minimum z-value of the viewing volume.</param>
    /// <param name="zfar">Maximum z-value of the viewing volume.</param>
    /// <param name="result">When the method completes, contains the created projection matrix.</param>
    public static void Ortho(float width, float height, float znear, float zfar, out Matrix3 result)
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
    public static Matrix3 Ortho(float width, float height, float znear, float zfar)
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
    public static void OrthoOffCenter(float left, float right, float bottom, float top, float znear, float zfar, out Matrix3 result)
    {
        float zRange = 1.0f / (zfar - znear);

        result = Matrix3.Identity;
        result.M11 = 2.0f / (right - left);
        result.M22 = 2.0f / (top - bottom);
        result.M33 = zRange;
        result.M31 = (left + right) / (left - right);
        result.M32 = (top + bottom) / (bottom - top);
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
    public static Matrix3 OrthoOffCenter(float left, float right, float bottom, float top, float znear, float zfar)
    {
        OrthoOffCenter(left, right, bottom, top, znear, zfar, out var result);
        return result;
    }

    /// <summary>
    /// Creates a matrix that scales along the x-axis, and y-axis.
    /// </summary>
    /// <param name="scale">Scaling factor for all three axes.</param>
    /// <param name="result">When the method completes, contains the created scaling matrix.</param>
    public static void Scaling(in Vector2 scale, out Matrix3 result)
    {
        Scaling(scale.X, scale.Y, out result);
    }

    /// <summary>
    /// Creates a matrix that scales along the x-axis, and y-axis.
    /// </summary>
    /// <param name="scale">Scaling factor for all three axes.</param>
    /// <returns>The created scaling matrix.</returns>
    public static Matrix3 Scaling(Vector2 scale)
    {
        Scaling(scale, out var result);
        return result;
    }

    /// <summary>
    /// Creates a matrix that scales along the x-axis, y-axis, and y-axis.
    /// </summary>
    /// <param name="x">Scaling factor that is applied along the x-axis.</param>
    /// <param name="y">Scaling factor that is applied along the y-axis.</param>
    /// <param name="result">When the method completes, contains the created scaling matrix.</param>
    public static void Scaling(float x, float y, out Matrix3 result)
    {
        result = Identity;
        result.M11 = x;
        result.M22 = y;
    }

    /// <summary>
    /// Creates a matrix that scales along the x-axis, and y-axis.
    /// </summary>
    /// <param name="x">Scaling factor that is applied along the x-axis.</param>
    /// <param name="y">Scaling factor that is applied along the y-axis.</param>
    /// <param name="z">Scaling factor that is applied along the z-axis.</param>
    /// <returns>The created scaling matrix.</returns>
    public static Matrix3 Scaling(float x, float y, float z)
    {
        Scaling(x, y, out var result);
        return result;
    }

    /// <summary>
    /// Creates a matrix that uniformally scales along both axes.
    /// </summary>
    /// <param name="scale">The uniform scale that is applied along all axis.</param>
    /// <param name="result">When the method completes, contains the created scaling matrix.</param>
    public static void Scaling(float scale, out Matrix3 result)
    {
        result = Identity;
        result.M11 = result.M22 = scale;
    }

    /// <summary>
    /// Creates a matrix that uniformally scales along both axis.
    /// </summary>
    /// <param name="scale">The uniform scale that is applied along all axis.</param>
    /// <returns>The created scaling matrix.</returns>
    public static Matrix3 Scaling(float scale)
    {
        Scaling(scale, out var result);
        return result;
    }

    /// <summary>
    /// Creates a rotation matrix.
    /// </summary>
    /// <param name="angle">Angle of rotation in radians. Angles are measured counter-clockwise.</param>
    /// <param name="result">When the method completes, contains the created rotation matrix.</param>
    public static void Rotation(float angle, out Matrix3 result)
    {
        float cos = MathF.Cos(angle);
        float sin = MathF.Sin(angle);

        result = Identity;
        result.M11 = cos;
        result.M12 = sin;
        result.M21 = -sin;
        result.M22 = cos;
    }

    /// <summary>
    /// Creates a rotation matrix.
    /// </summary>
    /// <param name="angle">Angle of rotation in radians. Angles are measured counter-clockwise.</param>
    /// <returns>The created rotation matrix.</returns>
    public static Matrix3 Rotation(float angle)
    {
        Rotation(angle, out var result);
        return result;
    }


    /// <summary>
    /// Creates a translation matrix using the specified offsets.
    /// </summary>
    /// <param name="value">The offset for all three coordinate planes.</param>
    /// <param name="result">When the method completes, contains the created translation matrix.</param>
    public static void Translation(in Vector2 value, out Matrix3 result)
    {
        Translation(value.X, value.Y, out result);
    }

    /// <summary>
    /// Creates a translation matrix using the specified offsets.
    /// </summary>
    /// <param name="value">The offset for all three coordinate planes.</param>
    /// <returns>The created translation matrix.</returns>
    public static Matrix3 Translation(Vector2 value)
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
    public static void Translation(float x, float y, out Matrix3 result)
    {
        result = Identity;
        result.M31 = x;
        result.M32 = y;
    }

    /// <summary>
    /// Creates a translation matrix using the specified offsets.
    /// </summary>
    /// <param name="x">X-coordinate offset.</param>
    /// <param name="y">Y-coordinate offset.</param>
    /// <returns>The created translation matrix.</returns>
    public static Matrix3 Translation(float x, float y)
    {
        Translation(x, y, out var result);
        return result;
    }

    /// <summary>
    /// Creates a 2D affine transformation matrix.
    /// </summary>
    /// <param name="scaling">Scaling factor.</param>
    /// <param name="rotation">The rotation of the transformation.</param>
    /// <param name="translation">The translation factor of the transformation.</param>
    /// <param name="result">When the method completes, contains the created affine transformation matrix.</param>
    public static void AffineTransformation(float scaling, float rotation, in Vector2 translation, out Matrix3 result)
    {
        result = Scaling(scaling, scaling, 1.0f) * Rotation(rotation) * Translation(translation);
    }

    /// <summary>
    /// Creates a 2D affine transformation matrix.
    /// </summary>
    /// <param name="scaling">Scaling factor.</param>
    /// <param name="rotation">The rotation of the transformation.</param>
    /// <param name="translation">The translation factor of the transformation.</param>
    /// <returns>The created affine transformation matrix.</returns>
    public static Matrix3 AffineTransformation(float scaling, float rotation, Vector2 translation)
    {
        AffineTransformation(scaling, rotation, translation, out var result);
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
    public static void AffineTransformation(float scaling, in Vector2 rotationCenter, float rotation, in Vector2 translation, out Matrix3 result)
    {
        result = Scaling(scaling, scaling, 1.0f) * Translation((-rotationCenter)) * Rotation(rotation) *
                 Translation(rotationCenter) * Translation(translation);
    }

    /// <summary>
    /// Creates a 2D affine transformation matrix.
    /// </summary>
    /// <param name="scaling">Scaling factor.</param>
    /// <param name="rotationCenter">The center of the rotation.</param>
    /// <param name="rotation">The rotation of the transformation.</param>
    /// <param name="translation">The translation factor of the transformation.</param>
    /// <returns>The created affine transformation matrix.</returns>
    public static Matrix3 AffineTransformation2D(float scaling, Vector2 rotationCenter, float rotation, Vector2 translation)
    {
        AffineTransformation(scaling, rotationCenter, rotation, translation, out var result);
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
    public static void Transformation(in Vector2 scalingCenter, float scalingRotation, in Vector2 scaling, in Vector2 rotationCenter, float rotation, in Vector2 translation, out Matrix3 result)
    {
        result = Translation((-scalingCenter)) * Rotation(-scalingRotation) * Scaling(scaling) * Rotation(scalingRotation) * Translation(scalingCenter) *
                 Translation((-rotationCenter)) * Rotation(rotation) * Translation(rotationCenter) * Translation(translation);

        result.M33 = 1f;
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
    public static Matrix3 Transformation(Vector2 scalingCenter, float scalingRotation, Vector2 scaling, Vector2 rotationCenter, float rotation, Vector2 translation)
    {
        Transformation(scalingCenter, scalingRotation, scaling, rotationCenter, rotation, translation, out var result);
        return result;
    }

    readonly void ExternalSourceSizeCheck(int columns, int rows)
    {
        if (columns < 0) throw new ArgumentOutOfRangeException(nameof(columns), "The number of columns must not be negative.");
        if (rows < 0) throw new ArgumentOutOfRangeException(nameof(rows), "The number of rows must not be negative.");
        if (columns > 3) throw new ArgumentOutOfRangeException(nameof(columns), "The number of columns must be 3 or less.");
        if (rows > 3) throw new ArgumentOutOfRangeException(nameof(rows), "The number of rows must be 3 or less.");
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
        
    static ref MatrixDotnet UnsafeRefAsDotNet(in Matrix3 m) => ref Unsafe.As<Matrix3, MatrixDotnet>(ref Unsafe.AsRef(in m));
    static ref Matrix3 UnsafeRefFromDotNet(in MatrixDotnet m) => ref Unsafe.As<MatrixDotnet, Matrix3>(ref Unsafe.AsRef(in m));

    /// <summary>
    /// Adds two matrices.
    /// </summary>
    /// <param name="left">The first matrix to add.</param>
    /// <param name="right">The second matrix to add.</param>
    /// <returns>The sum of the two matrices.</returns>
    public static Matrix3 operator +(Matrix3 left, Matrix3 right)
    {
        Add(left, right, out var result);
        return result;
    }

    /// <summary>
    /// Assert a matrix (return it unchanged).
    /// </summary>
    /// <param name="value">The matrix to assert (unchange).</param>
    /// <returns>The asserted (unchanged) matrix.</returns>
    public static Matrix3 operator +(Matrix3 value) => value;

    /// <summary>
    /// Subtracts two matrices.
    /// </summary>
    /// <param name="left">The first matrix to subtract.</param>
    /// <param name="right">The second matrix to subtract.</param>
    /// <returns>The difference between the two matrices.</returns>
    public static Matrix3 operator -(Matrix3 left, Matrix3 right)
    {
        Subtract(left, right, out var result);
        return result;
    }

    /// <summary>
    /// Negates a matrix.
    /// </summary>
    /// <param name="value">The matrix to negate.</param>
    /// <returns>The negated matrix.</returns>
    public static Matrix3 operator -(Matrix3 value)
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
    public static Matrix3 operator *(float left, Matrix3 right)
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
    public static Matrix3 operator *(Matrix3 left, float right)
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
    public static Matrix3 operator *(Matrix3 left, Matrix3 right)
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
    public static Matrix3 operator /(in Matrix3 left, float right)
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
    public static Matrix3 operator /(in Matrix3 left, in Matrix3 right)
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
    public static bool operator ==(Matrix3 left, Matrix3 right) => left.Equals(right);

    /// <summary>
    /// Tests for inequality between two objects.
    /// </summary>
    /// <param name="left">The first value to compare.</param>
    /// <param name="right">The second value to compare.</param>
    /// <returns><c>true</c> if <paramref name="left"/> has a different value than <paramref name="right"/>; otherwise, <c>false</c>.</returns>
    public static bool operator !=(Matrix3 left, Matrix3 right) => !left.Equals(right);

    /// <summary>
    /// Returns a <see cref="string"/> that represents this instance.
    /// </summary>
    /// <returns>
    /// A <see cref="string"/> that represents this instance.
    /// </returns>
    public override string ToString() =>
        string.Format(CultureInfo.CurrentCulture, "[M11:{0} M12:{1} M13:{2}] [M21:{3} M22:{4} M23:{5}] [M31:{6} M32:{7} M33:{8}]",
            M11, M12, M13, M21, M22, M23, M31, M32, M33);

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

        return string.Format(format, CultureInfo.CurrentCulture, "[M11:{0} M12:{1} M13:{2}] [M21:{3} M22:{4} M23:{5}] [M31:{6} M32:{7} M33:{8}]",
            M11.ToString(format, CultureInfo.CurrentCulture), M12.ToString(format, CultureInfo.CurrentCulture), M13.ToString(format, CultureInfo.CurrentCulture),
            M21.ToString(format, CultureInfo.CurrentCulture), M22.ToString(format, CultureInfo.CurrentCulture), M23.ToString(format, CultureInfo.CurrentCulture),
            M31.ToString(format, CultureInfo.CurrentCulture), M32.ToString(format, CultureInfo.CurrentCulture), M33.ToString(format, CultureInfo.CurrentCulture));
    }

    /// <summary>
    /// Returns a <see cref="string"/> that represents this instance.
    /// </summary>
    /// <param name="formatProvider">The format provider.</param>
    /// <returns>
    /// A <see cref="string"/> that represents this instance.
    /// </returns>
    public string ToString(IFormatProvider? formatProvider) =>
        string.Format(formatProvider, "[M11:{0} M12:{1} M13:{2}] [M21:{3} M22:{4} M23:{5}] [M31:{6} M32:{7} M33:{8}]",
            M11.ToString(formatProvider), M12.ToString(formatProvider), M13.ToString(formatProvider),
            M21.ToString(formatProvider), M22.ToString(formatProvider), M23.ToString(formatProvider),
            M31.ToString(formatProvider), M32.ToString(formatProvider), M33.ToString(formatProvider));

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

        return string.Format(format, formatProvider, "[M11:{0} M12:{1} M13:{2}] [M21:{3} M22:{4} M23:{5}] [M31:{6} M32:{7} M33:{8}]",
            M11.ToString(format, formatProvider), M12.ToString(format, formatProvider), M13.ToString(format, formatProvider),
            M21.ToString(format, formatProvider), M22.ToString(format, formatProvider), M23.ToString(format, formatProvider),
            M31.ToString(format, formatProvider), M32.ToString(format, formatProvider), M33.ToString(format, formatProvider));
    }

    /// <summary>
    /// Returns a hash code for this instance.
    /// </summary>
    /// <returns>
    /// A hash code for this instance, suitable for use in hashing algorithms and data structures like a hash table.
    /// </returns>
    public readonly override int GetHashCode() =>
        M11.GetHashCode() + M12.GetHashCode() + M13.GetHashCode() +
        M21.GetHashCode() + M22.GetHashCode() + M23.GetHashCode() +
        M31.GetHashCode() + M32.GetHashCode() + M33.GetHashCode();

    /// <summary>
    /// Determines whether the specified <see cref="Matrix3"/> is equal to this instance.
    /// </summary>
    /// <param name="other">The <see cref="Matrix3"/> to compare with this instance.</param>
    /// <returns>
    /// <c>true</c> if the specified <see cref="Matrix3"/> is equal to this instance; otherwise, <c>false</c>.
    /// </returns>
    public readonly bool Equals(Matrix3 other) =>
        (MathF.Abs(other.M11 - M11) < MathUtil.ZeroTolerance &&
         MathF.Abs(other.M12 - M12) < MathUtil.ZeroTolerance &&
         MathF.Abs(other.M13 - M13) < MathUtil.ZeroTolerance &&

         MathF.Abs(other.M21 - M21) < MathUtil.ZeroTolerance &&
         MathF.Abs(other.M22 - M22) < MathUtil.ZeroTolerance &&
         MathF.Abs(other.M23 - M23) < MathUtil.ZeroTolerance &&

         MathF.Abs(other.M31 - M31) < MathUtil.ZeroTolerance &&
         MathF.Abs(other.M32 - M32) < MathUtil.ZeroTolerance &&
         MathF.Abs(other.M33 - M33) < MathUtil.ZeroTolerance);

    /// <summary>
    /// Determines whether the specified <see cref="object"/> is equal to this instance.
    /// </summary>
    /// <param name="value">The <see cref="object"/> to compare with this instance.</param>
    /// <returns>
    /// <c>true</c> if the specified <see cref="object"/> is equal to this instance; otherwise, <c>false</c>.
    /// </returns>
    public readonly override bool Equals(object? value) => value is Matrix3 matrix && Equals(matrix);
}