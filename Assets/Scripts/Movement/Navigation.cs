using UnityEngine;

public static class Navigation
{
    public static float GetSteerDirection(float currentRotation, Vector2 destination)
    {
        float targetAngle = Mathf.Atan2(destination.y, destination.x) * Mathf.Rad2Deg;
        float angleDifference = Mathf.DeltaAngle(currentRotation, targetAngle);
        return Mathf.Clamp(angleDifference, -1f, 1f);
    }
}
