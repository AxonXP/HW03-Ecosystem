using UnityEngine;

public static class VectorUtils
{
    // 1. Convert Vector2 to angle in degrees
    public static float VectorToAngle(Vector2 vector)
    {
        return Mathf.Atan2(vector.y, vector.x) * Mathf.Rad2Deg;
    }

    // 2. Convert angle in degrees to Vector2
    public static Vector2 AngleToVector(float angleDegrees)
    {
        float radians = angleDegrees * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
    }

    // 3. Rotate a Vector2 by a certain angle in degrees
    public static Vector2 RotateVector(Vector2 vector, float angleDegrees)
    {
        float radians = angleDegrees * Mathf.Deg2Rad;
        float cos = Mathf.Cos(radians);
        float sin = Mathf.Sin(radians);

        float newX = vector.x * cos - vector.y * sin;
        float newY = vector.x * sin + vector.y * cos;

        //Debug.Log("Vector entered: " + vector + " | Angle changed: " + angleDegrees + " | Final Vector: " + new Vector2(newX, newY));
        return new Vector2(newX, newY);
    }
}
