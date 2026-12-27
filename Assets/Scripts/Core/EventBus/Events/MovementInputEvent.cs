using UnityEngine;

public struct MovementInputEvent : IEvent
{
    public Vector2 movementInput;

    public MovementInputEvent(Vector2 movementInput) => this.movementInput = movementInput;
}