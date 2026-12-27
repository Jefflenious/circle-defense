using UnityEngine;

public class Enemy : Unit
{
    private Target target;
    private Vector2 _movementPrompt;

    protected override void Start()
    {
        base.Start();
        _movement = new LinearMovement(transform, _unitProps.MaxMoveSpeed, _unitProps.MaxRotationSpeed);
        AssignPlayerTarget();
    }
    
    private void Update()
    {
        MoveTowardsTarget();
    }

    private void AssignPlayerTarget()
    {
        target = new Target(GameManager.GetPlayer());
    }

    private void MoveTowardsTarget()
    {
        Vector2 distanceToTarget = (Vector2)transform.position - target.Position;
        float horizontalInput = Nav.GetSteerDirection(transform.rotation.eulerAngles.z, distanceToTarget);
        Move(new Vector2(horizontalInput, 1));
    }
}
