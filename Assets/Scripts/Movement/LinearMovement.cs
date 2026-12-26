using UnityEngine;

public class LinearMovement : Movement
{
    public LinearMovement(Transform owner, float speed, float rotationRate)
        : base(owner, speed, rotationRate)
    {
    }

    public override void Move(Vector2 value)
    {
        ForwardMove(value.y);
        RotationalMovement(value.x);
    }

    private void ForwardMove(float value)
    {
        _owner.Translate(Vector2.right * _speed * value * Time.deltaTime);
    }

    private void RotationalMovement(float value)
    {
        _owner.Rotate(Vector3.forward * -value * _rotationRate * Time.deltaTime);
    }
}