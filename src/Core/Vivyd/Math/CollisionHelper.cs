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
/*
 * This class is organized so that the least complex objects come first so that the least
 * complex objects will have the most methods in most cases. Note that not all shapes exist
 * at this time and not all shapes have a corresponding struct. Only the objects that have
 * a corresponding struct should come first in naming and in parameter order. The order of
 * complexity is as follows:
 * 
 * 1. Point
 * 2. Ray
 * 3. Segment
 * 4. Plane
 * 5. Triangle
 * 6. Polygon
 * 7. Box
 * 8. Sphere
 * 9. Ellipsoid
 * 10. Cylinder
 * 11. Cone
 * 12. Capsule
 * 13. Torus  
 * 14. Polyhedron
 * 15. Frustum
*/

/// <summary>
/// Contains static methods to help in determining intersections, containment, etc.
/// </summary>
public static class CollisionHelper
{
    /// <summary>
    /// Determines the closest point between a point and a triangle.
    /// </summary>
    /// <param name="point">The point to test.</param>
    /// <param name="vertex1">The first vertex to test.</param>
    /// <param name="vertex2">The second vertex to test.</param>
    /// <param name="vertex3">The third vertex to test.</param>
    /// <param name="result">When the method completes, contains the closest point between the two objects.</param>
    public static void ClosestPointPointTriangle(in Vector3 point, in Vector3 vertex1, in Vector3 vertex2, in Vector3 vertex3, out Vector3 result)
    {
        //Source: Real-Time Collision Detection by Christer Ericson
        //Reference: Page 136

        //Check if P in vertex region outside A
        var ab = vertex2 - vertex1;
        var ac = vertex3 - vertex1;
        var ap = point - vertex1;

        float d1 = Vector3.Dot(ab, ap);
        float d2 = Vector3.Dot(ac, ap);
        if (d1 <= 0.0f && d2 <= 0.0f)
        {
            result = vertex1; //Barycentric coordinates (1,0,0)
            return;
        }

        //Check if P in vertex region outside B
        var bp = point - vertex2;
        float d3 = Vector3.Dot(ab, bp);
        float d4 = Vector3.Dot(ac, bp);
        if (d3 >= 0.0f && d4 <= d3)
        {
            result = vertex2; // barycentric coordinates (0,1,0)
            return;
        }

        //Check if P in edge region of AB, if so return projection of P onto AB
        float vc = d1 * d4 - d3 * d2;
        if (vc <= 0.0f && d1 >= 0.0f && d3 <= 0.0f)
        {
            float v = d1 / (d1 - d3);
            result = vertex1 + v * ab; //Barycentric coordinates (1-v,v,0)
            return;
        }

        //Check if P in vertex region outside C
        var cp = point - vertex3;
        float d5 = Vector3.Dot(ab, cp);
        float d6 = Vector3.Dot(ac, cp);
        if (d6 >= 0.0f && d5 <= d6)
        {
            result = vertex3; //Barycentric coordinates (0,0,1)
            return;
        }

        //Check if P in edge region of AC, if so return projection of P onto AC
        float vb = d5 * d2 - d1 * d6;
        if (vb <= 0.0f && d2 >= 0.0f && d6 <= 0.0f)
        {
            float w = d2 / (d2 - d6);
            result = vertex1 + w * ac; //Barycentric coordinates (1-w,0,w)
            return;
        }

        //Check if P in edge region of BC, if so return projection of P onto BC
        float va = d3 * d6 - d5 * d4;
        if (va <= 0.0f && (d4 - d3) >= 0.0f && (d5 - d6) >= 0.0f)
        {
            float w = (d4 - d3) / ((d4 - d3) + (d5 - d6));
            result = vertex2 + w * (vertex3 - vertex2); //Barycentric coordinates (0,1-w,w)
            return;
        }

        //P inside face region. Compute Q through its barycentric coordinates (u,v,w)
        float denom = 1.0f / (va + vb + vc);
        float v2 = vb * denom;
        float w2 = vc * denom;
        result = vertex1 + ab * v2 + ac * w2; //= u*vertex1 + v*vertex2 + w*vertex3, u = va * denom = 1.0f - v - w
    }

    /// <summary>
    /// Determines the closest point between a <see cref="Plane"/> and a point.
    /// </summary>
    /// <param name="plane">The plane to test.</param>
    /// <param name="point">The point to test.</param>
    /// <param name="result">When the method completes, contains the closest point between the two objects.</param>
    public static void ClosestPointPlanePoint(in Plane plane, in Vector3 point, out Vector3 result)
    {
        //Source: Real-Time Collision Detection by Christer Ericson
        //Reference: Page 126

        Vector3.Dot(in plane.Normal, in point, out var dot);
        float t = dot - plane.D;

        result = point - (t * plane.Normal);
    }

    /// <summary>
    /// Determines the closest point between a <see cref="BoundingBox"/> and a point.
    /// </summary>
    /// <param name="box">The box to test.</param>
    /// <param name="point">The point to test.</param>
    /// <param name="result">When the method completes, contains the closest point between the two objects.</param>
    public static void ClosestPointBoxPoint(in BoundingBox box, in Vector3 point, out Vector3 result)
    {
        //Source: Real-Time Collision Detection by Christer Ericson
        //Reference: Page 130

        Vector3.Max(in point, in box.Min, out var temp);
        Vector3.Min(in temp, in box.Max, out result);
    }

    /// <summary>
    /// Determines the closest point between a <see cref="BoundingSphere"/> and a point.
    /// </summary>
    /// <param name="sphere">The bounding sphere.</param>
    /// <param name="point">The point to test.</param>
    /// <param name="result">When the method completes, contains the closest point between the two objects;
    /// or, if the point is directly in the center of the sphere, contains <see cref="Vector3.Zero"/>.</param>
    public static void ClosestPointSpherePoint(in BoundingSphere sphere, in Vector3 point, out Vector3 result)
    {
        //Source: Jorgy343
        //Reference: None

        //Get the unit direction from the sphere's center to the point.
        Vector3.Subtract(in point, in sphere.Center, out result);
        result.Normalize();

        //Multiply the unit direction by the sphere's radius to get a vector
        //the length of the sphere.
        result *= sphere.Radius;

        //Add the sphere's center to the direction to get a point on the sphere.
        result += sphere.Center;
    }

    /// <summary>
    /// Determines the closest point between a <see cref="BoundingSphere"/> and a <see cref="BoundingSphere"/>.
    /// </summary>
    /// <param name="sphere1">The first sphere to test.</param>
    /// <param name="sphere2">The second sphere to test.</param>
    /// <param name="result">When the method completes, contains the closest point between the two objects;
    /// or, if the point is directly in the center of the sphere, contains <see cref="Vector3.Zero"/>.</param>
    /// <remarks>
    /// If the two spheres are overlapping, but not directly ontop of each other, the closest point
    /// is the 'closest' point of intersection. This can also be considered is the deepest point of
    /// intersection.
    /// </remarks>
    public static void ClosestPointSphereSphere(in BoundingSphere sphere1, in BoundingSphere sphere2, out Vector3 result)
    {
        //Source: Jorgy343
        //Reference: None

        //Get the unit direction from the first sphere's center to the second sphere's center.
        Vector3.Subtract(in sphere2.Center, in sphere1.Center, out result);
        result.Normalize();

        //Multiply the unit direction by the first sphere's radius to get a vector
        //the length of the first sphere.
        result *= sphere1.Radius;

        //Add the first sphere's center to the direction to get a point on the first sphere.
        result += sphere1.Center;
    }

    /// <summary>
    /// Determines the distance between a <see cref="Plane"/> and a point.
    /// </summary>
    /// <param name="plane">The plane to test.</param>
    /// <param name="point">The point to test.</param>
    /// <returns>The distance between the two objects.</returns>
    public static float DistancePlanePoint(in Plane plane, in Vector3 point)
    {
        //Source: Real-Time Collision Detection by Christer Ericson
        //Reference: Page 127

        Vector3.Dot(in plane.Normal, in point, out var dot);
        return dot - plane.D;
    }

    /// <summary>
    /// Determines the distance between a <see cref="BoundingBox"/> and a point.
    /// </summary>
    /// <param name="box">The box to test.</param>
    /// <param name="point">The point to test.</param>
    /// <returns>The distance between the two objects.</returns>
    public static float DistanceBoxPoint(in BoundingBox box, in Vector3 point)
    {
        //Source: Real-Time Collision Detection by Christer Ericson
        //Reference: Page 131

        float distance = 0f;

        if (point.X < box.Min.X)
            distance += (box.Min.X - point.X) * (box.Min.X - point.X);
        if (point.X > box.Max.X)
            distance += (point.X - box.Max.X) * (point.X - box.Max.X);

        if (point.Y < box.Min.Y)
            distance += (box.Min.Y - point.Y) * (box.Min.Y - point.Y);
        if (point.Y > box.Max.Y)
            distance += (point.Y - box.Max.Y) * (point.Y - box.Max.Y);

        if (point.Z < box.Min.Z)
            distance += (box.Min.Z - point.Z) * (box.Min.Z - point.Z);
        if (point.Z > box.Max.Z)
            distance += (point.Z - box.Max.Z) * (point.Z - box.Max.Z);

        return MathF.Sqrt(distance);
    }

    /// <summary>
    /// Determines the distance between a <see cref="BoundingBox"/> and a <see cref="BoundingBox"/>.
    /// </summary>
    /// <param name="box1">The first box to test.</param>
    /// <param name="box2">The second box to test.</param>
    /// <returns>The distance between the two objects.</returns>
    public static float DistanceBoxBox(in BoundingBox box1, in BoundingBox box2)
    {
        //Source:
        //Reference:

        float distance = 0f;

        //Distance for X.
        if (box1.Min.X > box2.Max.X)
        {
            float delta = box2.Max.X - box1.Min.X;
            distance += delta * delta;
        }
        else if (box2.Min.X > box1.Max.X)
        {
            float delta = box1.Max.X - box2.Min.X;
            distance += delta * delta;
        }

        //Distance for Y.
        if (box1.Min.Y > box2.Max.Y)
        {
            float delta = box2.Max.Y - box1.Min.Y;
            distance += delta * delta;
        }
        else if (box2.Min.Y > box1.Max.Y)
        {
            float delta = box1.Max.Y - box2.Min.Y;
            distance += delta * delta;
        }

        //Distance for Z.
        if (box1.Min.Z > box2.Max.Z)
        {
            float delta = box2.Max.Z - box1.Min.Z;
            distance += delta * delta;
        }
        else if (box2.Min.Z > box1.Max.Z)
        {
            float delta = box1.Max.Z - box2.Min.Z;
            distance += delta * delta;
        }

        return MathF.Sqrt(distance);
    }

    /// <summary>
    /// Determines the distance between a <see cref="BoundingSphere"/> and a point.
    /// </summary>
    /// <param name="sphere">The sphere to test.</param>
    /// <param name="point">The point to test.</param>
    /// <returns>The distance between the two objects.</returns>
    public static float DistanceSpherePoint(in BoundingSphere sphere, in Vector3 point)
    {
        //Source: Jorgy343
        //Reference: None

        Vector3.Distance(in sphere.Center, in point, out var distance);
        distance -= sphere.Radius;

        return MathF.Max(distance, 0f);
    }

    /// <summary>
    /// Determines the distance between a <see cref="BoundingSphere"/> and a <see cref="BoundingSphere"/>.
    /// </summary>
    /// <param name="sphere1">The first sphere to test.</param>
    /// <param name="sphere2">The second sphere to test.</param>
    /// <returns>The distance between the two objects.</returns>
    public static float DistanceSphereSphere(in BoundingSphere sphere1, in BoundingSphere sphere2)
    {
        //Source: Jorgy343
        //Reference: None

        Vector3.Distance(in sphere1.Center, in sphere2.Center, out var distance);
        distance -= sphere1.Radius + sphere2.Radius;

        return MathF.Max(distance, 0f);
    }

    /// <summary>
    /// Determines whether there is an intersection between a <see cref="Ray"/> and a point.
    /// </summary>
    /// <param name="ray">The ray to test.</param>
    /// <param name="point">The point to test.</param>
    /// <returns>Whether the two objects intersect.</returns>
    public static bool RayIntersectsPoint(in Ray ray, in Vector3 point)
    {
        //Source: RayIntersectsSphere
        //Reference: None

        Vector3.Subtract(in ray.Position, in point, out var m);

        //Same thing as RayIntersectsSphere except that the radius of the sphere (point)
        //is the epsilon for zero.
        float b = Vector3.Dot(m, ray.Direction);
        float c = Vector3.Dot(m, m) - MathUtil.ZeroTolerance;

        if (c > 0f && b > 0f)
            return false;

        float discriminant = b * b - c;

        if (discriminant < 0f)
            return false;

        return true;
    }

    /// <summary>
    /// Determines whether there is an intersection between a <see cref="Ray"/> and a <see cref="Ray"/>.
    /// </summary>
    /// <param name="ray1">The first ray to test.</param>
    /// <param name="ray2">The second ray to test.</param>
    /// <param name="point">When the method completes, contains the point of intersection,
    /// or <see cref="Vector3.Zero"/> if there was no intersection.</param>
    /// <returns>Whether the two objects intersect.</returns>
    /// <remarks>
    /// This method performs a ray vs ray intersection test based on the following formula
    /// from Goldman.
    /// <code>s = det([o_2 - o_1, d_2, d_1 x d_2]) / ||d_1 x d_2||^2</code>
    /// <code>t = det([o_2 - o_1, d_1, d_1 x d_2]) / ||d_1 x d_2||^2</code>
    /// Where o_1 is the position of the first ray, o_2 is the position of the second ray,
    /// d_1 is the normalized direction of the first ray, d_2 is the normalized direction
    /// of the second ray, det denotes the determinant of a matrix, x denotes the cross
    /// product, [ ] denotes a matrix, and || || denotes the length or magnitude of a vector.
    /// </remarks>
    public static bool RayIntersectsRay(in Ray ray1, in Ray ray2, out Vector3 point)
    {
        //Source: Real-Time Rendering, Third Edition
        //Reference: Page 780

        Vector3.Cross(in ray1.Direction, in ray2.Direction, out var cross);
        float denominator = cross.Length();

        //Lines are parallel.
        if (MathF.Abs(denominator) < MathUtil.ZeroTolerance)
        {
            //Lines are parallel and on top of each other.
            if (MathF.Abs(ray2.Position.X - ray1.Position.X) < MathUtil.ZeroTolerance &&
                MathF.Abs(ray2.Position.Y - ray1.Position.Y) < MathUtil.ZeroTolerance &&
                MathF.Abs(ray2.Position.Z - ray1.Position.Z) < MathUtil.ZeroTolerance)
            {
                point = Vector3.Zero;
                return true;
            }
        }

        denominator = denominator * denominator;

        //3x3 matrix for the first ray.
        float m11 = ray2.Position.X - ray1.Position.X;
        float m12 = ray2.Position.Y - ray1.Position.Y;
        float m13 = ray2.Position.Z - ray1.Position.Z;
        float m21 = ray2.Direction.X;
        float m22 = ray2.Direction.Y;
        float m23 = ray2.Direction.Z;
        float m31 = cross.X;
        float m32 = cross.Y;
        float m33 = cross.Z;

        //Determinant of first matrix.
        float dets =
            m11 * m22 * m33 +
            m12 * m23 * m31 +
            m13 * m21 * m32 -
            m11 * m23 * m32 -
            m12 * m21 * m33 -
            m13 * m22 * m31;

        //3x3 matrix for the second ray.
        m21 = ray1.Direction.X;
        m22 = ray1.Direction.Y;
        m23 = ray1.Direction.Z;

        //Determinant of the second matrix.
        float dett =
            m11 * m22 * m33 +
            m12 * m23 * m31 +
            m13 * m21 * m32 -
            m11 * m23 * m32 -
            m12 * m21 * m33 -
            m13 * m22 * m31;

        //t values of the point of intersection.
        float s = dets / denominator;
        float t = dett / denominator;

        //The points of intersection.
        Vector3 point1 = ray1.Position + (s * ray1.Direction);
        Vector3 point2 = ray2.Position + (t * ray2.Direction);

        //If the points are not equal, no intersection has occurred.
        if (MathF.Abs(point2.X - point1.X) > MathUtil.ZeroTolerance ||
            MathF.Abs(point2.Y - point1.Y) > MathUtil.ZeroTolerance ||
            MathF.Abs(point2.Z - point1.Z) > MathUtil.ZeroTolerance)
        {
            point = Vector3.Zero;
            return false;
        }

        point = point1;
        return true;
    }

    /// <summary>
    /// Determines whether there is an intersection between a <see cref="Ray"/> and a <see cref="Plane"/>.
    /// </summary>
    /// <param name="ray">The ray to test.</param>
    /// <param name="plane">The plane to test.</param>
    /// <param name="distance">When the method completes, contains the distance of the intersection,
    /// or 0 if there was no intersection.</param>
    /// <returns>Whether the two objects intersect.</returns>
    public static bool RayIntersectsPlane(in Ray ray, in Plane plane, out float distance)
    {
        //Source: Real-Time Collision Detection by Christer Ericson
        //Reference: Page 175

        Vector3.Dot(in plane.Normal, in ray.Direction, out var direction);

        if (MathF.Abs(direction) < MathUtil.ZeroTolerance)
        {
            distance = 0f;
            return false;
        }

        Vector3.Dot(in plane.Normal, in ray.Position, out var position);
        distance = (-plane.D - position) / direction;

        if (distance >= 0) return true;
        if (distance < -MathUtil.ZeroTolerance)
        {
            distance = 0;
            return false;
        }

        distance = 0f;

        return true;
    }

    /// <summary>
    /// Determines whether there is an intersection between a <see cref="Ray"/> and a <see cref="Plane"/>.
    /// </summary>
    /// <param name="ray">The ray to test.</param>
    /// <param name="plane">The plane to test</param>
    /// <param name="point">When the method completes, contains the point of intersection,
    /// or <see cref="Vector3.Zero"/> if there was no intersection.</param>
    /// <returns>Whether the two objects intersected.</returns>
    public static bool RayIntersectsPlane(in Ray ray, in Plane plane, out Vector3 point)
    {
        //Source: Real-Time Collision Detection by Christer Ericson
        //Reference: Page 175

        if (!RayIntersectsPlane(in ray, in plane, out float distance))
        {
            point = Vector3.Zero;
            return false;
        }

        point = ray.Position + (ray.Direction * distance);
        return true;
    }

    /// <summary>
    /// Determines whether there is an intersection between a <see cref="Ray"/> and a triangle.
    /// </summary>
    /// <param name="ray">The ray to test.</param>
    /// <param name="vertex1">The first vertex of the triangle to test.</param>
    /// <param name="vertex2">The second vertex of the triagnle to test.</param>
    /// <param name="vertex3">The third vertex of the triangle to test.</param>
    /// <param name="distance">When the method completes, contains the distance of the intersection,
    /// or 0 if there was no intersection.</param>
    /// <returns>Whether the two objects intersected.</returns>
    /// <remarks>
    /// This method tests if the ray intersects either the front or back of the triangle.
    /// If the ray is parallel to the triangle's plane, no intersection is assumed to have
    /// happened. If the intersection of the ray and the triangle is behind the origin of
    /// the ray, no intersection is assumed to have happened. In both cases of assumptions,
    /// this method returns false.
    /// </remarks>
    public static bool RayIntersectsTriangle(in Ray ray, in Vector3 vertex1, in Vector3 vertex2, in Vector3 vertex3, out float distance)
    {
        //Source: Fast Minimum Storage Ray / Triangle Intersection
        //Reference: http://www.cs.virginia.edu/~gfx/Courses/2003/ImageSynthesis/papers/Acceleration/Fast%20MinimumStorage%20RayTriangle%20Intersection.pdf

        //Compute vectors along two edges of the triangle.
        Vector3 edge1, edge2;

        //Edge 1
        edge1.X = vertex2.X - vertex1.X;
        edge1.Y = vertex2.Y - vertex1.Y;
        edge1.Z = vertex2.Z - vertex1.Z;

        //Edge2
        edge2.X = vertex3.X - vertex1.X;
        edge2.Y = vertex3.Y - vertex1.Y;
        edge2.Z = vertex3.Z - vertex1.Z;

        //Cross product of ray direction and edge2 - first part of determinant.
        Vector3 directioncrossedge2;
        directioncrossedge2.X = (ray.Direction.Y * edge2.Z) - (ray.Direction.Z * edge2.Y);
        directioncrossedge2.Y = (ray.Direction.Z * edge2.X) - (ray.Direction.X * edge2.Z);
        directioncrossedge2.Z = (ray.Direction.X * edge2.Y) - (ray.Direction.Y * edge2.X);

        //Compute the determinant.
        //Dot product of edge1 and the first part of determinant.
        float determinant = (edge1.X * directioncrossedge2.X) + (edge1.Y * directioncrossedge2.Y) + (edge1.Z * directioncrossedge2.Z);

        //If the ray is parallel to the triangle plane, there is no collision.
        //This also means that we are not culling, the ray may hit both the
        //back and the front of the triangle.
        if (determinant > -MathUtil.ZeroTolerance && determinant < MathUtil.ZeroTolerance)
        {
            distance = 0f;
            return false;
        }

        float inversedeterminant = 1.0f / determinant;

        //Calculate the U parameter of the intersection point.
        Vector3 distanceVector;
        distanceVector.X = ray.Position.X - vertex1.X;
        distanceVector.Y = ray.Position.Y - vertex1.Y;
        distanceVector.Z = ray.Position.Z - vertex1.Z;

        float triangleU;
        triangleU = (distanceVector.X * directioncrossedge2.X) + (distanceVector.Y * directioncrossedge2.Y) + (distanceVector.Z * directioncrossedge2.Z);
        triangleU *= inversedeterminant;

        //Make sure it is inside the triangle.
        if (triangleU < 0f || triangleU > 1f)
        {
            distance = 0f;
            return false;
        }

        //Calculate the V parameter of the intersection point.
        Vector3 distancecrossedge1;
        distancecrossedge1.X = (distanceVector.Y * edge1.Z) - (distanceVector.Z * edge1.Y);
        distancecrossedge1.Y = (distanceVector.Z * edge1.X) - (distanceVector.X * edge1.Z);
        distancecrossedge1.Z = (distanceVector.X * edge1.Y) - (distanceVector.Y * edge1.X);

        float triangleV;
        triangleV = ((ray.Direction.X * distancecrossedge1.X) + (ray.Direction.Y * distancecrossedge1.Y)) + (ray.Direction.Z * distancecrossedge1.Z);
        triangleV *= inversedeterminant;

        //Make sure it is inside the triangle.
        if (triangleV < 0f || triangleU + triangleV > 1f)
        {
            distance = 0f;
            return false;
        }

        //Compute the distance along the ray to the triangle.
        float raydistance;
        raydistance = (edge2.X * distancecrossedge1.X) + (edge2.Y * distancecrossedge1.Y) + (edge2.Z * distancecrossedge1.Z);
        raydistance *= inversedeterminant;

        //Is the triangle behind the ray origin?
        if (raydistance < 0f)
        {
            distance = 0f;
            return false;
        }

        distance = raydistance;
        return true;
    }

    /// <summary>
    /// Determines whether there is an intersection between a <see cref="Ray"/> and a triangle.
    /// </summary>
    /// <param name="ray">The ray to test.</param>
    /// <param name="vertex1">The first vertex of the triangle to test.</param>
    /// <param name="vertex2">The second vertex of the triangle to test.</param>
    /// <param name="vertex3">The third vertex of the triangle to test.</param>
    /// <param name="point">When the method completes, contains the point of intersection,
    /// or <see cref="Vector3.Zero"/> if there was no intersection.</param>
    /// <returns>Whether the two objects intersected.</returns>
    public static bool RayIntersectsTriangle(in Ray ray, in Vector3 vertex1, in Vector3 vertex2, in Vector3 vertex3, out Vector3 point)
    {
        if (!RayIntersectsTriangle(in ray, in vertex1, in vertex2, in vertex3, out float distance))
        {
            point = Vector3.Zero;
            return false;
        }

        point = ray.Position + (ray.Direction * distance);
        return true;
    }

    /// <summary>
    /// Determines whether there is an intersection between a <see cref="Ray"/> and a rectangle (2D).
    /// </summary>
    /// <param name="ray">The ray to test</param>
    /// <param name="rectangleWorldMatrix">The world matrix applied on the rectangle</param>
    /// <param name="rectangleSize">The size of the rectangle in 3D</param>
    /// <param name="normalAxis">The index of axis defining the normal of the rectangle in the world. This value should be 0, 1 or 2</param>
    /// <param name="intersectionPoint">The position of the intersection point in the world</param>
    /// <returns><value>true</value> if the ray and rectangle intersects.</returns>
    public static bool RayIntersectsRectangle(in Ray ray, in Matrix4 rectangleWorldMatrix, in Vector3 rectangleSize, int normalAxis, out Vector3 intersectionPoint)
    {
        bool intersects;

        int testAxis1;
        int testAxis2;
        switch (normalAxis)
        {
            case 0:
                testAxis1 = 1;
                testAxis2 = 2;
                break;
            case 1:
                testAxis1 = 2;
                testAxis2 = 0;
                break;
            case 2:
                testAxis1 = 0;
                testAxis2 = 1;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(normalAxis));
        }

        var rectanglePosition = new Vector3(rectangleWorldMatrix.M41, rectangleWorldMatrix.M42, rectangleWorldMatrix.M43);

        var normalRowStart = normalAxis << 2;
        var plane = new Plane(rectanglePosition, new Vector3(rectangleWorldMatrix[normalRowStart], rectangleWorldMatrix[normalRowStart + 1], rectangleWorldMatrix[normalRowStart + 2]));

        // early exist the planes were parallels 
        if (!plane.Intersects(in ray, out intersectionPoint))
            return false;

        // the position of the intersection point with respect to the rectangle center
        var intersectionInRectangle = intersectionPoint - rectanglePosition;

        // optimization for the simple but very frequent case where the element is not rotated
        if (rectangleWorldMatrix.M12 == 0 && rectangleWorldMatrix.M13 == 0 &&
            rectangleWorldMatrix.M21 == 0 && rectangleWorldMatrix.M23 == 0 &&
            rectangleWorldMatrix.M31 == 0 && rectangleWorldMatrix.M32 == 0)
        {
            var halfSize1 = MathF.Abs(rectangleWorldMatrix[(testAxis1 << 2) + testAxis1] * rectangleSize[testAxis1] / 2f);
            var halfSize2 = MathF.Abs(rectangleWorldMatrix[(testAxis2 << 2) + testAxis2] * rectangleSize[testAxis2] / 2f);

            intersects = -halfSize1 <= intersectionInRectangle[testAxis1] && intersectionInRectangle[testAxis1] <= halfSize1 &&
                         -halfSize2 <= intersectionInRectangle[testAxis2] && intersectionInRectangle[testAxis2] <= halfSize2;
        }
        // general case: decompose the rectangle into two triangles and check that all angles are less than 180 degrees in at least one of the triangles.
        else
        {
            // find the most significant component of the plane normal
            var normalTestIndex = 0;
            for (int i = 1; i < 3; i++)
            {
                if (MathF.Abs(plane.Normal[i]) > MathF.Abs(plane.Normal[normalTestIndex]))
                    normalTestIndex = i;
            }
            var normalSign = MathF.Sign(plane.Normal[normalTestIndex]);

            // the base vector
            var base1 = rectangleSize[testAxis1] * new Vector3(rectangleWorldMatrix[(testAxis1 << 2)], rectangleWorldMatrix[(testAxis1 << 2) + 1], rectangleWorldMatrix[(testAxis1 << 2) + 2]) / 2;
            var base2 = rectangleSize[testAxis2] * new Vector3(rectangleWorldMatrix[(testAxis2 << 2)], rectangleWorldMatrix[(testAxis2 << 2) + 1], rectangleWorldMatrix[(testAxis2 << 2) + 2]) / 2;

            // build the first triangle and perform the test
            var v1 = -base1 - base2 - intersectionInRectangle;
            var v2 = +base1 - base2 - intersectionInRectangle;
            var v3 = +base1 + base2 - intersectionInRectangle;

            intersects = MathF.Sign(Vector3.Cross(v1, v2)[normalTestIndex]) == normalSign &&
                         MathF.Sign(Vector3.Cross(v2, v3)[normalTestIndex]) == normalSign &&
                         MathF.Sign(Vector3.Cross(v3, v1)[normalTestIndex]) == normalSign;

            // early exit on success
            if (intersects)
                return true;

            // build second triangle and perform the test
            v1 = -base1 - base2 - intersectionInRectangle;
            v2 = +base1 + base2 - intersectionInRectangle;
            v3 = -base1 + base2 - intersectionInRectangle;

            intersects = MathF.Sign(Vector3.Cross(v1, v2)[normalTestIndex]) == normalSign &&
                         MathF.Sign(Vector3.Cross(v2, v3)[normalTestIndex]) == normalSign &&
                         MathF.Sign(Vector3.Cross(v3, v1)[normalTestIndex]) == normalSign;
        }

        return intersects;
    }

    /// <summary>
    /// Determines whether there is an intersection between a <see cref="Ray"/> and a <see cref="BoundingBox"/>.
    /// </summary>
    /// <param name="ray">The ray to test.</param>
    /// <param name="box">The box to test.</param>
    /// <param name="distance">When the method completes, contains the distance of the intersection,
    /// or 0 if there was no intersection.</param>
    /// <returns>Whether the two objects intersected.</returns>
    public static bool RayIntersectsBox(in Ray ray, in BoundingBox box, out float distance)
    {
        //Source: Real-Time Collision Detection by Christer Ericson
        //Reference: Page 179

        distance = 0f;
        float tmax = float.MaxValue;

        if (MathF.Abs(ray.Direction.X) < MathUtil.ZeroTolerance)
        {
            if (ray.Position.X < box.Min.X || ray.Position.X > box.Max.X)
            {
                distance = 0f;
                return false;
            }
        }
        else
        {
            float inverse = 1.0f / ray.Direction.X;
            float t1 = (box.Min.X - ray.Position.X) * inverse;
            float t2 = (box.Max.X - ray.Position.X) * inverse;

            if (t1 > t2)
            {
                (t1, t2) = (t2, t1);
            }

            distance = MathF.Max(t1, distance);
            tmax = MathF.Min(t2, tmax);

            if (distance > tmax)
            {
                distance = 0f;
                return false;
            }
        }

        if (MathF.Abs(ray.Direction.Y) < MathUtil.ZeroTolerance)
        {
            if (ray.Position.Y < box.Min.Y || ray.Position.Y > box.Max.Y)
            {
                distance = 0f;
                return false;
            }
        }
        else
        {
            float inverse = 1.0f / ray.Direction.Y;
            float t1 = (box.Min.Y - ray.Position.Y) * inverse;
            float t2 = (box.Max.Y - ray.Position.Y) * inverse;

            if (t1 > t2)
            {
                (t1, t2) = (t2, t1);
            }

            distance = MathF.Max(t1, distance);
            tmax = MathF.Min(t2, tmax);

            if (distance > tmax)
            {
                distance = 0f;
                return false;
            }
        }

        if (MathF.Abs(ray.Direction.Z) < MathUtil.ZeroTolerance)
        {
            if (ray.Position.Z < box.Min.Z || ray.Position.Z > box.Max.Z)
            {
                distance = 0f;
                return false;
            }
        }
        else
        {
            float inverse = 1.0f / ray.Direction.Z;
            float t1 = (box.Min.Z - ray.Position.Z) * inverse;
            float t2 = (box.Max.Z - ray.Position.Z) * inverse;

            if (t1 > t2)
            {
                (t1, t2) = (t2, t1);
            }

            distance = MathF.Max(t1, distance);
            tmax = MathF.Min(t2, tmax);

            if (distance > tmax)
            {
                distance = 0f;
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Determines whether there is an intersection between a <see cref="Ray"/> and a <see cref="Plane"/>.
    /// </summary>
    /// <param name="ray">The ray to test.</param>
    /// <param name="box">The box to test.</param>
    /// <param name="point">When the method completes, contains the point of intersection,
    /// or <see cref="Vector3.Zero"/> if there was no intersection.</param>
    /// <returns>Whether the two objects intersected.</returns>
    public static bool RayIntersectsBox(in Ray ray, in BoundingBox box, out Vector3 point)
    {
        if (!RayIntersectsBox(in ray, in box, out float distance))
        {
            point = Vector3.Zero;
            return false;
        }

        point = ray.Position + (ray.Direction * distance);
        return true;
    }

    /// <summary>
    /// Determines whether there is an intersection between a <see cref="Ray"/> and a <see cref="BoundingSphere"/>.
    /// </summary>
    /// <param name="ray">The ray to test.</param>
    /// <param name="sphere">The sphere to test.</param>
    /// <param name="distance">When the method completes, contains the distance of the intersection,
    /// or 0 if there was no intersection.</param>
    /// <returns>Whether the two objects intersected.</returns>
    public static bool RayIntersectsSphere(in Ray ray, in BoundingSphere sphere, out float distance)
    {
        //Source: Real-Time Collision Detection by Christer Ericson
        //Reference: Page 177

        Vector3.Subtract(in ray.Position, in sphere.Center, out var m);

        float b = Vector3.Dot(m, ray.Direction);
        float c = Vector3.Dot(m, m) - (sphere.Radius * sphere.Radius);

        if (c > 0f && b > 0f)
        {
            distance = 0f;
            return false;
        }

        float discriminant = b * b - c;

        if (discriminant < 0f)
        {
            distance = 0f;
            return false;
        }

        distance = -b - MathF.Sqrt(discriminant);

        if (distance < 0f)
            distance = 0f;

        return true;
    }

    /// <summary>
    /// Determines whether there is an intersection between a <see cref="Ray"/> and a <see cref="BoundingSphere"/>. 
    /// </summary>
    /// <param name="ray">The ray to test.</param>
    /// <param name="sphere">The sphere to test.</param>
    /// <param name="point">When the method completes, contains the point of intersection,
    /// or <see cref="Vector3.Zero"/> if there was no intersection.</param>
    /// <returns>Whether the two objects intersected.</returns>
    public static bool RayIntersectsSphere(in Ray ray, in BoundingSphere sphere, out Vector3 point)
    {
        if (!RayIntersectsSphere(in ray, in sphere, out float distance))
        {
            point = Vector3.Zero;
            return false;
        }

        point = ray.Position + (ray.Direction * distance);
        return true;
    }

    /// <summary>
    /// Determines whether there is an intersection between a <see cref="Plane"/> and a point.
    /// </summary>
    /// <param name="plane">The plane to test.</param>
    /// <param name="point">The point to test.</param>
    /// <returns>Whether the two objects intersected.</returns>
    public static PlaneIntersectionType PlaneIntersectsPoint(in Plane plane, in Vector3 point)
    {
        Vector3.Dot(in plane.Normal, in point, out var distance);
        distance += plane.D;

        if (distance > 0f)
            return PlaneIntersectionType.Front;

        if (distance < 0f)
            return PlaneIntersectionType.Back;

        return PlaneIntersectionType.Intersecting;
    }

    /// <summary>
    /// Determines whether there is an intersection between a <see cref="Plane"/> and a <see cref="Plane"/>.
    /// </summary>
    /// <param name="plane1">The first plane to test.</param>
    /// <param name="plane2">The second plane to test.</param>
    /// <returns>Whether the two objects intersected.</returns>
    public static bool PlaneIntersectsPlane(in Plane plane1, in Plane plane2)
    {
        Vector3.Cross(in plane1.Normal, in plane2.Normal, out var direction);

        //If direction is the zero vector, the planes are parallel and possibly
        //coincident. It is not an intersection. The dot product will tell us.
        Vector3.Dot(in direction, in direction, out var denominator);

        return MathF.Abs(denominator) >= MathUtil.ZeroTolerance;
    }

    /// <summary>
    /// Determines whether there is an intersection between a <see cref="Plane"/> and a <see cref="Plane"/>.
    /// </summary>
    /// <param name="plane1">The first plane to test.</param>
    /// <param name="plane2">The second plane to test.</param>
    /// <param name="line">When the method completes, contains the line of intersection
    /// as a <see cref="Ray"/>, or a zero ray if there was no intersection.</param>
    /// <returns>Whether the two objects intersected.</returns>
    /// <remarks>
    /// Although a ray is set to have an origin, the ray returned by this method is really
    /// a line in three dimensions which has no real origin. The ray is considered valid when
    /// both the positive direction is used and when the negative direction is used.
    /// </remarks>
    public static bool PlaneIntersectsPlane(in Plane plane1, in Plane plane2, out Ray line)
    {
        //Source: Real-Time Collision Detection by Christer Ericson
        //Reference: Page 207

        Vector3.Cross(in plane1.Normal, in plane2.Normal, out var direction);

        //If direction is the zero vector, the planes are parallel and possibly
        //coincident. It is not an intersection. The dot product will tell us.
        Vector3.Dot(in direction, in direction, out var denominator);

        //We assume the planes are normalized, therefore the denominator
        //only serves as a parallel and coincident check. Otherwise we need
        //to deivide the point by the denominator.
        if (MathF.Abs(denominator) < MathUtil.ZeroTolerance)
        {
            line = new Ray();
            return false;
        }

        var temp = plane1.D * plane2.Normal - plane2.D * plane1.Normal;
        Vector3.Cross(in temp, in direction, out var point);

        line.Position = point;
        line.Direction = direction;
        line.Direction.Normalize();

        return true;
    }

    /// <summary>
    /// Determines whether there is an intersection between a <see cref="Plane"/> and a triangle.
    /// </summary>
    /// <param name="plane">The plane to test.</param>
    /// <param name="vertex1">The first vertex of the triangle to test.</param>
    /// <param name="vertex2">The second vertex of the triagnle to test.</param>
    /// <param name="vertex3">The third vertex of the triangle to test.</param>
    /// <returns>Whether the two objects intersected.</returns>
    public static PlaneIntersectionType PlaneIntersectsTriangle(in Plane plane, in Vector3 vertex1, in Vector3 vertex2, in Vector3 vertex3)
    {
        //Source: Real-Time Collision Detection by Christer Ericson
        //Reference: Page 207

        var test1 = PlaneIntersectsPoint(in plane, in vertex1);
        var test2 = PlaneIntersectsPoint(in plane, in vertex2);
        var test3 = PlaneIntersectsPoint(in plane, in vertex3);

        if (test1 == PlaneIntersectionType.Front && test2 == PlaneIntersectionType.Front && test3 == PlaneIntersectionType.Front)
            return PlaneIntersectionType.Front;

        if (test1 == PlaneIntersectionType.Back && test2 == PlaneIntersectionType.Back && test3 == PlaneIntersectionType.Back)
            return PlaneIntersectionType.Back;

        return PlaneIntersectionType.Intersecting;
    }

    /// <summary>
    /// Determines whether there is an intersection between a <see cref="Plane"/> and a <see cref="BoundingBox"/>.
    /// </summary>
    /// <param name="plane">The plane to test.</param>
    /// <param name="box">The box to test.</param>
    /// <returns>Whether the two objects intersected.</returns>
    public static PlaneIntersectionType PlaneIntersectsBox(in Plane plane, in BoundingBox box)
    {
        //Source: Real-Time Collision Detection by Christer Ericson
        //Reference: Page 161

        Vector3 min;
        Vector3 max;

        max.X = (plane.Normal.X >= 0.0f) ? box.Min.X : box.Max.X;
        max.Y = (plane.Normal.Y >= 0.0f) ? box.Min.Y : box.Max.Y;
        max.Z = (plane.Normal.Z >= 0.0f) ? box.Min.Z : box.Max.Z;
        min.X = (plane.Normal.X >= 0.0f) ? box.Max.X : box.Min.X;
        min.Y = (plane.Normal.Y >= 0.0f) ? box.Max.Y : box.Min.Y;
        min.Z = (plane.Normal.Z >= 0.0f) ? box.Max.Z : box.Min.Z;

        Vector3.Dot(in plane.Normal, in max, out var distance);

        if (distance + plane.D > 0.0f)
            return PlaneIntersectionType.Front;

        distance = Vector3.Dot(plane.Normal, min);

        if (distance + plane.D < 0.0f)
            return PlaneIntersectionType.Back;

        return PlaneIntersectionType.Intersecting;
    }

    /// <summary>
    /// Determines whether there is an intersection between a <see cref="Plane"/> and a <see cref="BoundingSphere"/>.
    /// </summary>
    /// <param name="plane">The plane to test.</param>
    /// <param name="sphere">The sphere to test.</param>
    /// <returns>Whether the two objects intersected.</returns>
    public static PlaneIntersectionType PlaneIntersectsSphere(in Plane plane, in BoundingSphere sphere)
    {
        //Source: Real-Time Collision Detection by Christer Ericson
        //Reference: Page 160

        Vector3.Dot(in plane.Normal, in sphere.Center, out var distance);
        distance += plane.D;

        if (distance > sphere.Radius)
            return PlaneIntersectionType.Front;

        if (distance < -sphere.Radius)
            return PlaneIntersectionType.Back;

        return PlaneIntersectionType.Intersecting;
    }

    // TODO: actually test this
    /// <summary>
    /// Determines whether there is an intersection between a <see cref="BoundingBox"/> and a triangle.
    /// </summary>
    /// <param name="box">The box to test.</param>
    /// <param name="vertex1">The first vertex of the triangle to test.</param>
    /// <param name="vertex2">The second vertex of the triagnle to test.</param>
    /// <param name="vertex3">The third vertex of the triangle to test.</param>
    /// <returns>Whether the two objects intersected.</returns>
    public static bool BoxIntersectsTriangle(in BoundingBox box, in Vector3 vertex1, in Vector3 vertex2, in Vector3 vertex3)
    {
        // https://github.com/juj/MathGeoLib/blob/master/src/Geometry/Triangle.cpp#L714

        Vector3.Min(vertex1, vertex2, out var minTemp);
        Vector3.Min(vertex3, minTemp, out var tMin);

        Vector3.Max(vertex1, vertex2, out var maxTemp);
        Vector3.Max(vertex3, maxTemp, out var tMax);

        if (tMin.X >= box.Max.X || tMax.X <= box.Min.X 
                                || tMin.Y >= box.Max.Y || tMax.Y <= box.Min.Y 
                                || tMin.Z >= box.Max.Z || tMax.Z <= box.Min.Z)
            return false;

        return SATBoxTriangle(box, vertex1, vertex2, vertex3);
    }

    //TODO: test
    static bool SATBoxTriangle(in BoundingBox box, in Vector3 vertex1, in Vector3 vertex2, in Vector3 vertex3)
    {
        var center = box.Center;
        var h = box.Max - center;

        var t = new[] { vertex2 - vertex1, vertex3 - vertex1, vertex3 - vertex2 };

        var ac = vertex1 - center;

        var n = Vector3.Cross(t[0], t[1]);
        float s = Vector3.Dot(n, ac);
        float r = MathF.Abs(Vector3.Dot(h, VectorAbs(n)));
        if (MathF.Abs(s) >= r)
            return false;

        var at = new[] { VectorAbs(t[0]), VectorAbs(t[1]), VectorAbs(t[2]) };

        var bc = vertex2 - center;
        var cc = vertex3 - center;

        // SAT test all cross-axes.
        // The following is a fully unrolled loop of this code, stored here for reference:
        /*
        float d1, d2, a1, a2;
        const vec e[3] = { DIR_VEC(1, 0, 0), DIR_VEC(0, 1, 0), DIR_VEC(0, 0, 1) };
        for(int i = 0; i < 3; ++i)
            for(int j = 0; j < 3; ++j)
            {
                vec axis = Cross(e[i], t[j]);
                ProjectToAxis(axis, d1, d2);
                aabb.ProjectToAxis(axis, a1, a2);
                if (d2 <= a1 || d1 >= a2) return false;
            }
        */

        // eX <cross> t[0]
        float d1 = t[0].Y * ac.Z - t[0].Z * ac.Y;
        float d2 = t[0].Y * cc.Z - t[0].Z * cc.Y;
        float tc = (d1 + d2) * 0.5f;
        r = MathF.Abs(h.Y * at[0].Z + h.Z * at[0].Y);
        if (r + MathF.Abs(tc - d1) < MathF.Abs(tc))
            return false;

        // eX <cross> t[1]
        d1 = t[1].Y * ac.Z - t[1].Z * ac.Y;
        d2 = t[1].Y * bc.Z - t[1].Z * bc.Y;
        tc = (d1 + d2) * 0.5f;
        r = MathF.Abs(h.Y * at[1].Z + h.Z * at[1].Y);
        if (r + MathF.Abs(tc - d1) < MathF.Abs(tc))
            return false;

        // eX <cross> t[2]
        d1 = t[2].Y * ac.Z - t[2].Z * ac.Y;
        d2 = t[2].Y * bc.Z - t[2].Z * bc.Y;
        tc = (d1 + d2) * 0.5f;
        r = MathF.Abs(h.Y * at[2].Z + h.Z * at[2].Y);
        if (r + MathF.Abs(tc - d1) < MathF.Abs(tc))
            return false;

        // eY <cross> t[0]
        d1 = t[0].Z * ac.X - t[0].X * ac.Z;
        d2 = t[0].Z * cc.X - t[0].X * cc.Z;
        tc = (d1 + d2) * 0.5f;
        r = MathF.Abs(h.X * at[0].Z + h.Z * at[0].X);
        if (r + MathF.Abs(tc - d1) < MathF.Abs(tc))
            return false;

        // eY <cross> t[1]
        d1 = t[1].Z * ac.X - t[1].X * ac.Z;
        d2 = t[1].Z * bc.X - t[1].X * bc.Z;
        tc = (d1 + d2) * 0.5f;
        r = MathF.Abs(h.X * at[1].Z + h.Z * at[1].X);
        if (r + MathF.Abs(tc - d1) < MathF.Abs(tc))
            return false;

        // eY <cross> t[2]
        d1 = t[2].Z * ac.X - t[2].X * ac.Z;
        d2 = t[2].Z * bc.X - t[2].X * bc.Z;
        tc = (d1 + d2) * 0.5f;
        r = MathF.Abs(h.X * at[2].Z + h.Z * at[2].X);
        if (r + MathF.Abs(tc - d1) < MathF.Abs(tc))
            return false;

        // eZ <cross> t[0]
        d1 = t[0].X * ac.Y - t[0].Y * ac.X;
        d2 = t[0].X * cc.Y - t[0].Y * cc.X;
        tc = (d1 + d2) * 0.5f;
        r = MathF.Abs(h.Y * at[0].X + h.X * at[0].Y);
        if (r + MathF.Abs(tc - d1) < MathF.Abs(tc))
            return false;

        // eZ <cross> t[1]
        d1 = t[1].X * ac.Y - t[1].Y * ac.X;
        d2 = t[1].X * bc.Y - t[1].Y * bc.X;
        tc = (d1 + d2) * 0.5f;
        r = MathF.Abs(h.Y * at[1].X + h.X * at[1].Y);
        if (r + MathF.Abs(tc - d1) < MathF.Abs(tc))
            return false;

        // eZ <cross> t[2]
        d1 = t[2].X * ac.Y - t[2].Y * ac.X;
        d2 = t[2].X * bc.Y - t[2].Y * bc.X;
        tc = (d1 + d2) * 0.5f;
        r = MathF.Abs(h.Y * at[2].X + h.X * at[2].Y);
        if (r + MathF.Abs(tc - d1) < MathF.Abs(tc))
            return false;

        // No separating axis exists, the AABB and triangle intersect.
        return true;

        Vector3 VectorAbs(in Vector3 v) => new(MathF.Abs(v.X), MathF.Abs(v.Y), MathF.Abs(v.Z));
    }


    /// <summary>
    /// Determines whether there is an intersection between a <see cref="BoundingBox"/> and a <see cref="BoundingBox"/>.
    /// </summary>
    /// <param name="box1">The first box to test.</param>
    /// <param name="box2">The second box to test.</param>
    /// <returns>Whether the two objects intersected.</returns>
    public static bool BoxIntersectsBox(in BoundingBox box1, in BoundingBox box2)
    {
        if (box1.Min.X > box2.Max.X || box2.Min.X > box1.Max.X)
            return false;

        if (box1.Min.Y > box2.Max.Y || box2.Min.Y > box1.Max.Y)
            return false;

        if (box1.Min.Z > box2.Max.Z || box2.Min.Z > box1.Max.Z)
            return false;

        return true;
    }

    /// <summary>
    /// Determines whether there is an intersection between a <see cref="BoundingBox"/> and a <see cref="BoundingSphere"/>.
    /// </summary>
    /// <param name="box">The box to test.</param>
    /// <param name="sphere">The sphere to test.</param>
    /// <returns>Whether the two objects intersected.</returns>
    public static bool BoxIntersectsSphere(in BoundingBox box, in BoundingSphere sphere)
    {
        //Source: Real-Time Collision Detection by Christer Ericson
        //Reference: Page 166

        Vector3.Clamp(in sphere.Center, in box.Min, in box.Max, out var vector);
        float distance = Vector3.DistanceSquared(sphere.Center, vector);

        return distance <= sphere.Radius * sphere.Radius;
    }

    /// <summary>
    /// Determines whether there is an intersection between a <see cref="BoundingSphere"/> and a triangle.
    /// </summary>
    /// <param name="sphere">The sphere to test.</param>
    /// <param name="vertex1">The first vertex of the triangle to test.</param>
    /// <param name="vertex2">The second vertex of the triagnle to test.</param>
    /// <param name="vertex3">The third vertex of the triangle to test.</param>
    /// <returns>Whether the two objects intersected.</returns>
    public static bool SphereIntersectsTriangle(in BoundingSphere sphere, in Vector3 vertex1, in Vector3 vertex2, in Vector3 vertex3)
    {
        //Source: Real-Time Collision Detection by Christer Ericson
        //Reference: Page 167

        ClosestPointPointTriangle(in sphere.Center, in vertex1, in vertex2, in vertex3, out var point);
        Vector3 v = point - sphere.Center;

        Vector3.Dot(in v, in v, out var dot);

        return dot <= sphere.Radius * sphere.Radius;
    }

    /// <summary>
    /// Determines whether there is an intersection between a <see cref="BoundingSphere"/> and a <see cref="BoundingSphere"/>.
    /// </summary>
    /// <param name="sphere1">First sphere to test.</param>
    /// <param name="sphere2">Second sphere to test.</param>
    /// <returns>Whether the two objects intersected.</returns>
    public static bool SphereIntersectsSphere(in BoundingSphere sphere1, in BoundingSphere sphere2)
    {
        float radiisum = sphere1.Radius + sphere2.Radius;
        return Vector3.DistanceSquared(sphere1.Center, sphere2.Center) <= radiisum * radiisum;
    }

    /// <summary>
    /// Determines whether a <see cref="BoundingBox"/> contains a point.
    /// </summary>
    /// <param name="box">The box to test.</param>
    /// <param name="point">The point to test.</param>
    /// <returns>The type of containment the two objects have.</returns>
    public static ContainmentType BoxContainsPoint(in BoundingBox box, in Vector3 point)
    {
        if (box.Min.X <= point.X && box.Max.X >= point.X &&
            box.Min.Y <= point.Y && box.Max.Y >= point.Y &&
            box.Min.Z <= point.Z && box.Max.Z >= point.Z)
        {
            return ContainmentType.Contains;
        }

        return ContainmentType.Disjoint;
    }

    //TODO: test
    /// <summary>
    /// Determines whether a <see cref="BoundingBox"/> contains a triangle.
    /// </summary>
    /// <param name="box">The box to test.</param>
    /// <param name="vertex1">The first vertex of the triangle to test.</param>
    /// <param name="vertex2">The second vertex of the triagnle to test.</param>
    /// <param name="vertex3">The third vertex of the triangle to test.</param>
    /// <returns>The type of containment the two objects have.</returns>
    public static ContainmentType BoxContainsTriangle(in BoundingBox box, in Vector3 vertex1, in Vector3 vertex2, in Vector3 vertex3)
    {
        var test1 = BoxContainsPoint(box, vertex1);
        var test2 = BoxContainsPoint(box, vertex2);
        var test3 = BoxContainsPoint(box, vertex3);

        if (test1 == ContainmentType.Contains && test2 == ContainmentType.Contains && test3 == ContainmentType.Contains)
            return ContainmentType.Contains;

        if (test1 == ContainmentType.Contains || test2 == ContainmentType.Contains || test3 == ContainmentType.Contains)
            return ContainmentType.Intersects;

        return SATBoxTriangle(box, vertex1, vertex2, vertex3) ? ContainmentType.Intersects : ContainmentType.Disjoint;
    }

    /// <summary>
    /// Determines whether a <see cref="BoundingBox"/> contains a <see cref="BoundingBox"/>.
    /// </summary>
    /// <param name="box1">The first box to test.</param>
    /// <param name="box2">The second box to test.</param>
    /// <returns>The type of containment the two objects have.</returns>
    public static ContainmentType BoxContainsBox(in BoundingBox box1, in BoundingBox box2)
    {
        if (box1.Max.X < box2.Min.X || box1.Min.X > box2.Max.X)
            return ContainmentType.Disjoint;

        if (box1.Max.Y < box2.Min.Y || box1.Min.Y > box2.Max.Y)
            return ContainmentType.Disjoint;

        if (box1.Max.Z < box2.Min.Z || box1.Min.Z > box2.Max.Z)
            return ContainmentType.Disjoint;

        if (box1.Min.X <= box2.Min.X && (box2.Max.X <= box1.Max.X &&
                                                 box1.Min.Y <= box2.Min.Y && box2.Max.Y <= box1.Max.Y) &&
            box1.Min.Z <= box2.Min.Z && box2.Max.Z <= box1.Max.Z)
        {
            return ContainmentType.Contains;
        }

        return ContainmentType.Intersects;
    }

    /// <summary>
    /// Determines whether a <see cref="BoundingBox"/> contains a <see cref="BoundingSphere"/>.
    /// </summary>
    /// <param name="box">The box to test.</param>
    /// <param name="sphere">The sphere to test.</param>
    /// <returns>The type of containment the two objects have.</returns>
    public static ContainmentType BoxContainsSphere(in BoundingBox box, in BoundingSphere sphere)
    {
        Vector3.Clamp(in sphere.Center, in box.Min, in box.Max, out var vector);
        float distance = Vector3.DistanceSquared(sphere.Center, vector);

        if (distance > sphere.Radius * sphere.Radius)
            return ContainmentType.Disjoint;

        if (((box.Min.X + sphere.Radius <= sphere.Center.X) && (sphere.Center.X <= box.Max.X - sphere.Radius) && (box.Max.X - box.Min.X > sphere.Radius)) &&
            ((box.Min.Y + sphere.Radius <= sphere.Center.Y) && (sphere.Center.Y <= box.Max.Y - sphere.Radius) && (box.Max.Y - box.Min.Y > sphere.Radius)) &&
            ((box.Min.Z + sphere.Radius <= sphere.Center.Z) && (sphere.Center.Z <= box.Max.Z - sphere.Radius) && (box.Max.Z - box.Min.Z > sphere.Radius)))
        {
            return ContainmentType.Contains;
        }

        return ContainmentType.Intersects;
    }

    /// <summary>
    /// Determines whether a <see cref="BoundingSphere"/> contains a point.
    /// </summary>
    /// <param name="sphere">The sphere to test.</param>
    /// <param name="point">The point to test.</param>
    /// <returns>The type of containment the two objects have.</returns>
    public static ContainmentType SphereContainsPoint(in BoundingSphere sphere, in Vector3 point)
    {
        if (Vector3.DistanceSquared(point, sphere.Center) <= sphere.Radius * sphere.Radius)
            return ContainmentType.Contains;

        return ContainmentType.Disjoint;
    }

    /// <summary>
    /// Determines whether a <see cref="BoundingSphere"/> contains a triangle.
    /// </summary>
    /// <param name="sphere">The sphere to test.</param>
    /// <param name="vertex1">The first vertex of the triangle to test.</param>
    /// <param name="vertex2">The second vertex of the triagnle to test.</param>
    /// <param name="vertex3">The third vertex of the triangle to test.</param>
    /// <returns>The type of containment the two objects have.</returns>
    public static ContainmentType SphereContainsTriangle(in BoundingSphere sphere, in Vector3 vertex1, in Vector3 vertex2, in Vector3 vertex3)
    {
        //Source: Jorgy343
        //Reference: None

        ContainmentType test1 = SphereContainsPoint(in sphere, in vertex1);
        ContainmentType test2 = SphereContainsPoint(in sphere, in vertex2);
        ContainmentType test3 = SphereContainsPoint(in sphere, in vertex3);

        if (test1 == ContainmentType.Contains && test2 == ContainmentType.Contains && test3 == ContainmentType.Contains)
            return ContainmentType.Contains;

        if (SphereIntersectsTriangle(in sphere, in vertex1, in vertex2, in vertex3))
            return ContainmentType.Intersects;

        return ContainmentType.Disjoint;
    }

    /// <summary>
    /// Determines whether a <see cref="BoundingSphere"/> contains a <see cref="BoundingBox"/>.
    /// </summary>
    /// <param name="sphere">The sphere to test.</param>
    /// <param name="box">The box to test.</param>
    /// <returns>The type of containment the two objects have.</returns>
    public static ContainmentType SphereContainsBox(in BoundingSphere sphere, in BoundingBox box)
    {
        Vector3 vector;

        if (!BoxIntersectsSphere(in box, in sphere))
            return ContainmentType.Disjoint;

        float radiussquared = sphere.Radius * sphere.Radius;
        vector.X = sphere.Center.X - box.Min.X;
        vector.Y = sphere.Center.Y - box.Max.Y;
        vector.Z = sphere.Center.Z - box.Max.Z;

        if (vector.LengthSquared() > radiussquared)
            return ContainmentType.Intersects;

        vector.X = sphere.Center.X - box.Max.X;
        vector.Y = sphere.Center.Y - box.Max.Y;
        vector.Z = sphere.Center.Z - box.Max.Z;

        if (vector.LengthSquared() > radiussquared)
            return ContainmentType.Intersects;

        vector.X = sphere.Center.X - box.Max.X;
        vector.Y = sphere.Center.Y - box.Min.Y;
        vector.Z = sphere.Center.Z - box.Max.Z;

        if (vector.LengthSquared() > radiussquared)
            return ContainmentType.Intersects;

        vector.X = sphere.Center.X - box.Min.X;
        vector.Y = sphere.Center.Y - box.Min.Y;
        vector.Z = sphere.Center.Z - box.Max.Z;

        if (vector.LengthSquared() > radiussquared)
            return ContainmentType.Intersects;

        vector.X = sphere.Center.X - box.Min.X;
        vector.Y = sphere.Center.Y - box.Max.Y;
        vector.Z = sphere.Center.Z - box.Min.Z;

        if (vector.LengthSquared() > radiussquared)
            return ContainmentType.Intersects;

        vector.X = sphere.Center.X - box.Max.X;
        vector.Y = sphere.Center.Y - box.Max.Y;
        vector.Z = sphere.Center.Z - box.Min.Z;

        if (vector.LengthSquared() > radiussquared)
            return ContainmentType.Intersects;

        vector.X = sphere.Center.X - box.Max.X;
        vector.Y = sphere.Center.Y - box.Min.Y;
        vector.Z = sphere.Center.Z - box.Min.Z;

        if (vector.LengthSquared() > radiussquared)
            return ContainmentType.Intersects;

        vector.X = sphere.Center.X - box.Min.X;
        vector.Y = sphere.Center.Y - box.Min.Y;
        vector.Z = sphere.Center.Z - box.Min.Z;

        if (vector.LengthSquared() > radiussquared)
            return ContainmentType.Intersects;

        return ContainmentType.Contains;
    }

    /// <summary>
    /// Determines whether a <see cref="BoundingSphere"/> contains a <see cref="BoundingSphere"/>.
    /// </summary>
    /// <param name="sphere1">The first sphere to test.</param>
    /// <param name="sphere2">The second sphere to test.</param>
    /// <returns>The type of containment the two objects have.</returns>
    public static ContainmentType SphereContainsSphere(in BoundingSphere sphere1, in BoundingSphere sphere2)
    {
        float distance = Vector3.Distance(sphere1.Center, sphere2.Center);

        if (sphere1.Radius + sphere2.Radius < distance)
            return ContainmentType.Disjoint;

        if (sphere1.Radius - sphere2.Radius < distance)
            return ContainmentType.Intersects;

        return ContainmentType.Contains;
    }

    //TODO: test
    /// <summary>
    /// Determines whether a <see cref="BoundingFrustum" /> intersects or contains an AABB determined by its center and extent.
    /// Faster variant specific for frustum culling.
    /// </summary>
    /// <param name="frustum">The frustum.</param>
    /// <param name="boundingBoxExt">The bounding box ext.</param>
    /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
    public static bool FrustumContainsBox(in BoundingFrustum frustum, in BoundingBoxExt boundingBoxExt)
    {
        foreach (var plane in MemUtil.AsReadOnlySpan<BoundingFrustum, Plane>(frustum))
        {
            // Previous code:
            if (Vector3.Dot(boundingBoxExt.Center, plane.Normal)
                + boundingBoxExt.Extent.X * MathF.Abs(plane.Normal.X)
                + boundingBoxExt.Extent.Y * MathF.Abs(plane.Normal.Y)
                + boundingBoxExt.Extent.Z * MathF.Abs(plane.Normal.Z)
                <= -plane.D)
                return false;
        }

        return true;
/*
            unsafe
            {
                fixed (Plane* planeStart = &frustum.LeftPlane)
                fixed (Vector3* pExtent = &boundingBoxExt.Extent)
                {
                    var plane = planeStart;
                    for (int i = 0; i < 6; ++i)
                    {
                        // Previous code:
                        //if (Vector3.Dot(boundingBoxExt.Center, plane->Normal)
                        //    + boundingBoxExt.Extent.X * Math.Abs(plane->Normal.X)
                        //    + boundingBoxExt.Extent.Y * Math.Abs(plane->Normal.Y)
                        //    + boundingBoxExt.Extent.Z * Math.Abs(plane->Normal.Z)
                        //    <= -plane->D)

                        // Optimized version (only 1 dot and cheaper Math.Abs)
                        // https://fgiesen.wordpress.com/2010/10/17/view-frustum-culling/
                        // return dot3(center, plane) + dot3(extent, absPlane) <= -plane.w;
                        // or
                        // vector4 signFlip = componentwise_and(plane, 0x80000000);
                        // vector3 centerOffset = xor(extent, signFlip)
                        // dot3(center + centerOffset, plane) <= -plane.w;

                        uint val = (((uint*)&plane->Normal)[0] & 0x80000000) ^ ((uint*)pExtent)[0];
                        var dist = plane->Normal.X * ((*(float*)(&val)) + boundingBoxExt.Center.X);

                        val = (((uint*)&plane->Normal)[1] & 0x80000000) ^ ((uint*)pExtent)[1];
                        dist += plane->Normal.Y * ((*(float*)(&val)) + boundingBoxExt.Center.Y);

                        val = (((uint*)&plane->Normal)[2] & 0x80000000) ^ ((uint*)pExtent)[2];
                        dist += plane->Normal.Z * ((*(float*)(&val)) + boundingBoxExt.Center.Z);

                        if (dist <= -plane->D)
                            return false;

                        plane++;
                    }
                }

                return true;
            }
 */
    }

    /// <summary>
    /// Retrieves the nearest hit object starting from the position of the ray in the direction of the ray.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="objects">The objects that get tested for a collision with the ray.</param>
    /// <param name="ray">The ray.</param>
    /// <param name="hitObject">The hit object.</param>
    /// <param name="distance">The distance from the start of the ray.</param>
    /// <param name="point">The position of the collision.</param>
    /// <returns>Whether there was a hit.</returns>
    public static bool GetNearestHit<T>(IEnumerable<T> objects, in Ray ray, out T? hitObject, out float distance, out Vector3 point)
        where T : IIntersectableWithRay
    {
        bool hit = false;
        distance = float.PositiveInfinity;
        hitObject = default;

        foreach (var o in objects)
        {
            if (o.Intersects(in ray, out float d) && (d < distance))
            {
                distance = d;
                hitObject = o;
                hit = true;
            }
        }

        if (hit) hitObject!.Intersects(in ray, out point);
        else point = default;

        return hit;
    }
}