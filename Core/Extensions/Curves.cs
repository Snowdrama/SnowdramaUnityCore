using UnityEngine;


/// <summary>
/// take the position between start and end and move it "Up" this means angle isn't controlled
/// this should be like a perpindicular direction to the position and then rotated around the
/// axis made by startPosition->endPosition
/// </summary>
public static class Curves
{
    public static (Vector3 position, Quaternion rotation, Vector3 scale, Vector3 perpindicular, Vector3 perpindicularRotated) Curve(
        Vector3 startPosition,
        Quaternion startRotation,
        Vector3 startScale,
        Vector3 endPosition,
        Quaternion endRotation,
        Vector3 endScale,
        float lerpT,
        float arcHeight = 0.6f,
        float arcRotation = 0.0f,
        float arcBias = 0.5f)
    {
        //we make a linear lerpT into an Ease for animation
        var t = lerpT;

        //u is the inverse of t
        var u = 1.0f - t;

        //this axis is what we rotate around
        var axis = startPosition.DirectionTo(endPosition);

        //create a control point in the middle of the line
        //and move it up by some arc height and rotated around the axis
        //this isn't perfect as it will bias slightly
        //towards whichever point is higer in the Vector3.Up direction.
        //for example when picking up an item off
        //the ground, the end position is the player's hands
        //so the control is closer to endPosition than startPosition

        var perpindicular = Vector3Extensions.PerpindicularCounterClockwise(startPosition, endPosition, Vector3.up);
        var perpindicularRotated = Quaternion.AngleAxis(arcRotation, axis.normalized) * perpindicular;

        var control =
            //the bias makes it so I can control where along the line segment
            startPosition.Lerp(endPosition, arcBias) +
            //this makes a roughly perpindicular line to make the control arc
            (perpindicular.Rotated(axis.Normalized(), arcRotation) * arcHeight);



        //quadratic bexier curve
        var position =
            //U and T are effectively scalar values
            //they're the level of influence.
            //At:
            //u = 1.0 && t = 0.0 => startPosition is 100%
            //u = 0.5 && t = 0.5 => position is biased towards the control
            //u = 0.0 && t = 1.0 => endPosition is 100%
            (u * u * startPosition) + //u = 1.0 -> 0 
            (2.0f * u * t * control) +
            (t * t * endPosition);

        var rotation = Quaternion.Lerp(startRotation, endRotation, t);
        var scale = startScale.Lerp(endScale, t);

        return (position, rotation, scale, perpindicular, perpindicularRotated);
    }

    private static Vector3 CubicCurve(Vector3 start, Vector3 control1, Vector3 control2, Vector3 end, float t)
    {
        return (
            (((((-start + (3 * (control1 - control2)) + end) * t) + ((3 * (start + control2)) - (6 * control1))) * t) +
                (3 * (control1 - start))) * t) + start;
    }
}



