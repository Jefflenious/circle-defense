using UnityEngine;

public class Movement
{
    private Transform _player;
    private float _speed = 5f;
    
    public Movement(Transform transform)
    {
        _player = transform;
    }
    public void Move(float vertical, float horizontal)
    {
        Forward(vertical);
        Rotate(horizontal);
    }

    public void Forward(float vertical)
    {
        _player.Translate(Vector3.forward * vertical * _speed);
    }

    public void Rotate(float horizontal)
    {
        _player.Rotate(horizontal * _speed * Time.deltaTime, 0, 0, Space.Self);
    }

}
