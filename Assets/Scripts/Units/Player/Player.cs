using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : Unit
{
    [SerializeField] private Weapon weapon;
    
    protected override void Start()
    {
        base.Start();
        weapon.Init(transform);
        weapon.HoldTrigger();
    }
    
    private void Update()
    {
        Vector2 input = new Vector2(
            (Keyboard.current.dKey.isPressed ? 1 : 0) -
            (Keyboard.current.aKey.isPressed ? 1 : 0),

            (Keyboard.current.wKey.isPressed ? 1 : 0) -
            (Keyboard.current.sKey.isPressed ? 1 : 0)
        );

        Move(input);
    }
}
