using UnityEngine;

public class Enemy : Unit
{
    private Target _target;
    private Vector2 _movementPrompt;

    protected override void Start()
    {
        base.Start();
        Movement = new LinearMovement(transform, unitProps.MaxMoveSpeed, unitProps.MaxRotationSpeed);
        AssignPlayerTarget();
    }
    
    private void Update()
    {
        MoveTowardsTarget();
    }

    private void AssignPlayerTarget()
    {
        _target = new Target(GameManager.GetPlayer());
    }

    private void MoveTowardsTarget()
    {
        Vector2 distanceToTarget = (Vector2)transform.position - _target.Position;
        float horizontalInput = Nav.GetSteerDirection(transform.rotation.eulerAngles.z, distanceToTarget);
        Move(new Vector2(horizontalInput, 1));
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent(out IDamagable target))
        {
            target.TakeDamage(1);
            Destroy(gameObject);
        }
    }
}
