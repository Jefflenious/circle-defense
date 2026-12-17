using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput
{
    private Movement _movement;

    public PlayerInput(Movement movement)
    {
        _movement = movement;
    }

    public void Tick(float deltaTime)
    {
        float vertical = Input.GetAxis("Vertical") * deltaTime;
        float horizontal = Input.GetAxis("Horizontal") * deltaTime;
        _movement.Move(horizontal, vertical);
    }
}
