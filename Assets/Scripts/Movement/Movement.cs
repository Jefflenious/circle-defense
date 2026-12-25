using UnityEngine;

public class Movement
{
    private Transform _transform;
    private float _speed;
    private float _rotationRate;

    public Movement(Transform transform, float speed, float rotationRate)
    {
        _transform = transform;
        _speed = speed;
        _rotationRate = rotationRate;
    }

    public void Move(Vector2 value)
    {
        ForwardMove(value.y);
        RotationalMovement(value.x);
    }

    private void ForwardMove(float value)
    {
        _transform.Translate(Vector2.right * _speed * value * Time.deltaTime);
    }

    private void RotationalMovement(float value)
    {
        _transform.Rotate(Vector3.forward * -value * _rotationRate * Time.deltaTime);    
    }
}
