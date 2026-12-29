using UnityEngine;

public class Enemy : Unit
{
    private Target _target;
    private Vector2 _movementPrompt;

    protected override void Start()
    {
        base.Start();
        Bus<EnemySpawnEvent>.Raise(new EnemySpawnEvent(this));
        Movement = new LinearMovement(transform, unitProps.MaxMoveSpeed, unitProps.MaxRotationSpeed);
        AssignPlayerTarget();
    }
    
    private void Update()
    {
        MoveTowardsTarget();
    }

    private void AssignPlayerTarget()
    {
        Transform target = GameManager.GetBase();
        _target = new Target(target);
    }

    private void MoveTowardsTarget()
    {
        Vector2 distanceToTarget = _target.Position - (Vector2)transform.position;
        float horizontalInput = Nav.GetSteerDirection(transform.rotation.eulerAngles.z, distanceToTarget);
        Move(new Vector2(horizontalInput, 1));
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent(out IDamagable target))
        {
            target.TakeDamage(1);
            Die();
        }
    }

    protected override void Die()
    {
        Bus<EnemyDeathEvent>.Raise(new EnemyDeathEvent(this));
        base.Die();
    }
}
