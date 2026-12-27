using System;
using UnityEngine;

public abstract class Unit : MonoBehaviour, IDamagable
{
    [SerializeField] protected UnitSO unitTemplate;
    [SerializeReference] protected UnitProperties unitProps;
    
    protected Movement _movement;

    protected virtual void Awake()
    {
        if (unitTemplate != null)
            unitProps = unitTemplate.Resolve();
    }
    
    protected virtual void Start()
    {
        unitProps.Health.HealthDepleted += Die;
    }

    protected void Move(Vector2 direction)
    {
        _movement.Move(direction);
    }

    public void TakeDamage(float amount)
    {
        unitProps.Health.ChangeHealth(-amount);
    }

    private void Die()
    {
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        unitProps.Health.HealthDepleted -= Die;
    }
}
