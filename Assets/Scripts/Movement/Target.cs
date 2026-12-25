using UnityEngine;

public struct Target
{
    private Transform targetTransform;
    private Vector2 fixedPosition;

    public Target(Transform targetTransform)
    {
        this.targetTransform = targetTransform;
        fixedPosition = this.targetTransform != null? (Vector2)targetTransform.position : Vector2.zero;
    }

    public Target(Vector2 fixedPosition)
    {
        targetTransform = null;
        this.fixedPosition = fixedPosition;
    }

    public Vector2 Position => targetTransform != null ? (Vector2)targetTransform.position : fixedPosition;
}
