using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    private Transform _player;
    private Camera _cam;

    private Player _playerUnit;
    
    private void Start()
    {
        _cam = Camera.main;
        _player = GameManager.GetPlayer();
        _playerUnit = _player.GetComponent<Player>();
    }

    private void Update()
    {
        ReadMouseCursor();
    }

    private void ReadMouseCursor()
    {
        if (_player == null)
            return;
        
        Vector2 mousePosition = _cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 directionToMouse = mousePosition - (Vector2)_player.position;

        float degreesToMouse = Nav.GetAngleDifference(_player.eulerAngles.z, directionToMouse);
        float maxDegreesThisFrame = _playerUnit.MaxRotationSpeed * Time.deltaTime;
        float steer = Mathf.Clamp(-degreesToMouse / maxDegreesThisFrame, -1f, 1f);

        SendInput(new Vector2(steer, 1));
    }

    private void SendInput(Vector2 input)
    {
        Bus<MovementInputEvent>.Raise(new MovementInputEvent(input));
    }
}