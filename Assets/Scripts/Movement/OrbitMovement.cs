using UnityEngine;

public class OrbitMovement : Movement
{
    private readonly Orbit _orbit;
    private float orbitAngleRadians;
    
    public OrbitMovement(Transform owner, Orbit orbit, float speed, float rotationRate)
        : base(owner, speed, rotationRate)
    {
        _orbit = orbit;
        
        Vector2 offsetFromCenter = (Vector2)_owner.position - orbit.Center;
        orbitAngleRadians = Mathf.Atan2(offsetFromCenter.y, offsetFromCenter.x);
    }

    public override void Move(Vector2 value)
    {
        OrbitalMovement(value.y);
        RotationalMovement(value.x);
    }
    
    private void RotationalMovement(float value)
    {
        _owner.Rotate(Vector3.forward * (-value * _rotationRate * Time.deltaTime));
    }

    private void OrbitalMovement(float value)
    {
        Vector2 orbitTangent = new Vector2(-Mathf.Sin(orbitAngleRadians), Mathf.Cos(orbitAngleRadians));
        
        float alignment = Vector2.Dot(_owner.right, orbitTangent);
        
        float distanceThisFrame = alignment * value * Time.deltaTime * _speed;
        orbitAngleRadians += distanceThisFrame / _orbit.Radius;
        
        Vector2 directionFromCenter = new Vector2(Mathf.Cos(orbitAngleRadians), Mathf.Sin(orbitAngleRadians));
        _owner.position = _orbit.Center + directionFromCenter * _orbit.Radius;
    }
}
