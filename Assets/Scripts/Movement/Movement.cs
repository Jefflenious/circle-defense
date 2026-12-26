using UnityEngine;

public abstract class Movement : IMovement
{
    protected readonly Transform _owner;
    protected readonly float _speed;
    protected readonly float _rotationRate;

    protected Movement(Transform owner, float speed, float rotationRate)
    {
        _owner = owner;
        _speed = speed;
        _rotationRate = rotationRate;
    }

    public abstract void Move(Vector2 value);
}