using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    private Movement _movement;
    private PlayerInput _playerInput;
    
    private void Awake()
    {
        _movement = new Movement(transform);
        _playerInput = new PlayerInput(_movement);
    }

    private void Update()
    {
        _playerInput.Tick(Time.deltaTime);
    }
}
