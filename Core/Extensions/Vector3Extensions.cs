using System;
using UnityEngine;
public static class Vector3Extensions
{
    private static System.Random rand = new System.Random();
    /// <summary>
    /// Returns a vector as a string with it clamped to 2 digit precision
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static string LossyString(this Vector3 value)
    {
        return $"({value.x:F2}, {value.y:F2}, {value.x:F2})";
    }
    public static Vector3 RandomDirection()
    {
        return new Vector3(
            ((float)rand.NextDouble() * 2.0f) - 1.0f,
            ((float)rand.NextDouble() * 2.0f) - 1.0f,
            ((float)rand.NextDouble() * 2.0f) - 1.0f
        ).normalized;
    }

    public static Vector3 Floor(this Vector3 dir)
    {
        return new Vector3(Mathf.Floor(dir.x), Mathf.Floor(dir.y), Mathf.Floor(dir.z));
    }

    public static Vector3 Ceil(this Vector3 dir)
    {
        return new Vector3(Mathf.Ceil(dir.x), Mathf.Ceil(dir.y), Mathf.Ceil(dir.z));
    }

    public static Vector3 Round(this Vector3 dir)
    {
        return new Vector3(Mathf.Round(dir.x), Mathf.Round(dir.y), Mathf.Round(dir.z));
    }

    public static Vector3 Clamp(this Vector3 val, Vector3 min, Vector3 max)
    {
        return new Vector3(Mathf.Clamp(val.x, min.x, max.x), Mathf.Clamp(val.y, min.y, max.y), Mathf.Clamp(val.z, min.z, max.z));
    }

    public static Vector3 Normalized(this Vector3 val)
    {
        return val.normalized;
    }
    public static float Length(this Vector3 val)
    {
        return val.magnitude;
    }
    public static float LengthSquared(this Vector3 val)
    {
        return val.sqrMagnitude;
    }
    public static float Dot(this Vector3 one, Vector3 two)
    {
        return Vector3.Dot(one, two);
    }

    /// <summary>
    /// Silly wrapper because I can never remember the order of how to subtract a vector to get a direction.
    /// </summary>
    /// <param name="from">The starting point. </param>
    /// <param name="to">The end point. </param>
    /// <returns>A vector that goes from the starting point to the end point. </returns>
    public static Vector3 VectorTo(this Vector3 from, Vector3 to)
    {
        return to - from;
    }

    /// <summary>
    /// Get the normalized direction to a target
    /// </summary>
    /// <returns></returns>
    public static Vector3 DirectionTo(this Vector3 from, Vector3 to)
    {
        return from.VectorTo(to).normalized;
    }
    public static Vector3 ClampMagnitude(this Vector3 val, float magnitude)
    {
        if (val.LengthSquared() > magnitude * magnitude)
        {
            return val.Normalized() * magnitude;
        }
        return val;
    }
    public static Vector3 ClampLength(this Vector3 val, float length)
    {
        if (val.LengthSquared() > length * length)
        {
            return val.Normalized() * length;
        }
        return val;
    }

    /// <summary>
    /// Rotates a vector around an axis
    /// 
    /// NOTE: NEEDS TESTING!
    /// TODO: Test this
    /// </summary>
    /// <param name="val"></param>
    /// <param name="axis"></param>
    /// <param name="angle"></param>
    /// <returns></returns>
    public static Vector3 Rotated(this Vector3 val, Vector3 axis, float angle)
    {
        var rotation = Quaternion.AngleAxis(angle, axis) * val;
        return new Vector3(rotation.x, rotation.y, rotation.z);
    }


    public static Vector3 Lerp(this Vector3 from, Vector3 to, float t)
    {
        return Vector3.Lerp(from, to, t);
    }

    public static Vector3 LerpUnclamped(this Vector3 from, Vector3 to, float t)
    {
        return Vector3.LerpUnclamped(from, to, t);
    }

    private static Vector3 PerpendicularDirection(
        Vector3 start,
        Vector3 end,
        Vector3 otherPlanePoint,
        bool clockwise)
    {
        var line = end - start;
        var lineLengthSquared = line.LengthSquared();

        if (lineLengthSquared == 0f)
        {
            throw new ArgumentException("Start and End must be different points.");
        }

        var lineDirection = line.Normalized();
        var otherOffset = otherPlanePoint - start;

        // Remove the component parallel to the segment.
        var up = otherOffset - (otherOffset.Dot(lineDirection) * lineDirection);

        if (up.LengthSquared() == 0f)
        {
            throw new ArgumentException(
                "OtherPlanePoint must not lie on the line through Start and End.");
        }

        up = up.Normalized();

        return clockwise
            ? -up
            : up;
    }

    /// <summary>
    /// Returns a unit direction perpendicular to the segment, in the plane
    /// defined by the segment and OtherPlanePoint. Clockwise is defined as
    /// the direction opposite the projected OtherPlanePoint offset.
    /// </summary>
    public static Vector3 PerpindicularClockwise(
        Vector3 Start,
        Vector3 End,
        Vector3 OtherPlanePoint)
    {
        return PerpendicularDirection(Start, End, OtherPlanePoint, clockwise: true);
    }

    /// <summary>
    /// Returns a unit direction perpendicular to the segment, in the plane
    /// defined by the segment and OtherPlanePoint. Counter-clockwise is defined
    /// as the direction of the projected OtherPlanePoint offset.
    /// </summary>
    public static Vector3 PerpindicularCounterClockwise(
        Vector3 Start,
        Vector3 End,
        Vector3 OtherPlanePoint)
    {
        return PerpendicularDirection(Start, End, OtherPlanePoint, clockwise: false);
    }
}
