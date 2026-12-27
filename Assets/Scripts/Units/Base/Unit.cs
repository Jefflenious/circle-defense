using System;
using UnityEngine;

public abstract class Unit : MonoBehaviour, IDamagable
{
    [SerializeField] protected UnitProperties _unitProps;
    
    protected Movement _movement;
    
    protected virtual void Start()
    {
        _unitProps.Health.HealthDepleted += Die;
    }

    protected void Move(Vector2 direction)
    {
        _movement.Move(direction);
    }

    public void TakeDamage(float amount)
    {
        _unitProps.Health.ChangeHealth(-amount);
    }

    private void Die()
    {
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        _unitProps.Health.HealthDepleted -= Die;
    }
}
