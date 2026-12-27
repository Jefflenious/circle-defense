using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : Unit
{
    [SerializeField] private Weapon weapon;
    [SerializeField] private Orbit _orbit;
    
    protected override void Start()
    {
        base.Start();
        _movement = new OrbitMovement(transform, _orbit, _unitProps.MaxMoveSpeed, _unitProps.MaxRotationSpeed);
        weapon.Init(transform);
        weapon.HoldTrigger();
    }

    public void PushMoveInput(Vector2 input)
    {
        Move(input);
    }
}
