using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode_2026.utilities.numeric;

using System;
using System.Numerics;

/*
 Usage
var p1 = new Vector2(0, 0);
var p2 = new Vector2(10, 0);
var p3 = new Vector2(0, 10);

// Target: rotated 90 degrees CCW and shifted by (5, 2)
var q1 = new Vector2(5, 2);
var q2 = new Vector2(5, 12);
var q3 = new Vector2(-5, 2);

Matrix3x2 transform = AffineTransform.FromTrianglePairs(p1, p2, p3, q1, q2, q3);

// Transform any new point
Vector2 testPoint = new Vector2(5, 5);
Vector2 mappedPoint = Vector2.Transform(testPoint, transform); // Result: (0, 7)

 * */
internal static class AffineTransform
{
    public static Matrix3x2 FromTrianglePairs(
        Vector2 p1, Vector2 p2, Vector2 p3,
        Vector2 q1, Vector2 q2, Vector2 q3)
    {
        // Row-major setup: each point is a row [x, y, 1, 0]
        // The 4th column is set to [0, 0, 0, 1] to keep the 4x4 matrix invertible
        var source = new Matrix4x4(
            p1.X, p1.Y, 1f, 0f,
            p2.X, p2.Y, 1f, 0f,
            p3.X, p3.Y, 1f, 0f,
            0f, 0f, 0f, 1f
        );

        if (!Matrix4x4.Invert(source, out var invSource))
        {
            throw new ArgumentException("Source points are collinear; no unique affine transform exists.");
        }

        var target = new Matrix4x4(
            q1.X, q1.Y, 1f, 0f,
            q2.X, q2.Y, 1f, 0f,
            q3.X, q3.Y, 1f, 0f,
            0f, 0f, 0f, 1f
        );

        // M = P^-1 * Q
        Matrix4x4 result = invSource * target;

        // Extract the 3x2 affine transform (rows 1-3, columns 1-2)
        return new Matrix3x2(
            result.M11, result.M12,
            result.M21, result.M22,
            result.M31, result.M32
        );
    }
}
