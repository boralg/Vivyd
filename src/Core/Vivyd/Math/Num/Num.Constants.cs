/*
* Copyright (c) 2007-2010 SlimDX Group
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
/// Provides constants and static methods for common mathematical functions of numbers.
/// </summary>
public static partial class Num
{
    /// <summary>
    /// A value specifying the approximation of <see langword="e"/>, the natural logarithmic base.
    /// </summary>
    public const float E = 2.7182818284590452354f;

    /// <summary>
    /// A value specifying the approximation of the natural logarithm of 10.
    /// </summary>
    public const float Log10E = 0.4342944819f;

    /// <summary>
    /// A value specifying the approximation of the natural logarithm of 2.
    /// </summary>
    public const float Log2E = 1.44269504089f;

    /// <summary>
    /// A value specifying the approximation of <see langword="π"/>, which is 180 degrees.
    /// </summary>
    public const float Pi = 3.141592653589793239f;

    /// <summary>
    /// A value specifying the approximation of <see langword="2π"/>, which is 360 degrees.
    /// </summary>
    public const float TwoPi = 6.283185307179586477f;

    /// <summary>
    /// A value specifying the approximation of <see langword="π/2"/>, which is 90 degrees.
    /// </summary>
    public const float PiOverTwo = 1.570796326794896619f;

    /// <summary>
    /// A value specifying the approximation of <see langword="π/4"/>, which is 45 degrees.
    /// </summary>
    public const float PiOverFour = 0.785398163397448310f;

    /// <summary>
    /// The value for which all positive numbers smaller than are considered equal to zero.
    /// </summary>
    public const float ZeroTolerance = 1e-6f;
}