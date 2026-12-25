using UnityEngine;

public class Orbit : MonoBehaviour
{
    [SerializeField, Range(0.1f, 360f)] private float radius = 3f;
    [SerializeField, Min(0.01f)] private float width = 0.05f;
    
    public Vector2 Center => transform.position;
    public float Radius => radius;

    
}
