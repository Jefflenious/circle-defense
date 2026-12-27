using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    private Transform _player;
    private Camera _cam;

    private void Start()
    {
        _cam = Camera.main;
        _player = GameManager.GetPlayer();
    }

    private void Update()
    {
        ReadMouseCursor();
    }

    private void ReadMouseCursor()
    {
        Vector2 mousePosition = _cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 destination = (Vector2)_player.position - mousePosition;
        float steer = Nav.GetSteerDirection(_player.eulerAngles.z ,destination);
        
        SendInput(new Vector2(Mathf.Clamp(steer, -1f, 1f), 1));
    }

    private void SendInput(Vector2 input)
    {
        Bus<MovementInputEvent>.Raise(new MovementInputEvent(input));
    }
}