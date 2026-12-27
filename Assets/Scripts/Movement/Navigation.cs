using UnityEngine;

public static class Nav
{
    public static float GetSteerDirection(float currentZRotation, Vector2 destination)
    {
        float targetAngle = Mathf.Atan2(destination.y, destination.x) * Mathf.Rad2Deg;
        float angleDifference = Mathf.DeltaAngle(currentZRotation, targetAngle);
        return Mathf.Clamp(angleDifference, -1f, 1f);
    }
    
    public static float GetAngleDifference(float currentZRotation, Vector2 direction)
    {
        float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        return Mathf.DeltaAngle(currentZRotation, targetAngle);
    }
}
