using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : Unit
{
    [SerializeField] private Weapon weapon;
    [SerializeField] private Orbit orbit;
    
    protected override void Start()
    {
        base.Start();
        Movement = new OrbitMovement(transform, orbit, unitProps.MaxMoveSpeed, unitProps.MaxRotationSpeed);
        weapon.Init(transform);
        weapon.HoldTrigger();
    }

    public void PushMoveInput(Vector2 input)
    {
        Move(input);
    }
}
