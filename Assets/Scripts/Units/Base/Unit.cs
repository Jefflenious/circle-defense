using System;
using UnityEngine;

public abstract class Unit : MonoBehaviour, IDamagable
{
    [SerializeField] protected UnitSO unitTemplate;
    [SerializeReference] protected UnitProperties unitProps;
    
    protected Movement Movement;

    public float MaxRotationSpeed => unitProps.MaxRotationSpeed;
    public Health Health => unitProps.Health;
    
    protected virtual void Awake()
    {
        if (unitTemplate != null)
            unitProps = unitTemplate.Resolve();
    }

    public void Init(UnitSO source)
    {
        unitProps = source.Resolve();
        unitTemplate = source;
    }

    protected void Move(Vector2 direction)
    {
        Movement.Move(direction);
    }

    public void TakeDamage(float amount)
    {
        unitProps.Health.ChangeHealth(-amount);
    }

    protected virtual void Die()
    {
        Destroy(gameObject);
    }

    protected virtual void Start()
    {
        unitProps.Health.HealthDepleted += Die;
    }

    private void OnDisable()
    {
        unitProps.Health.HealthDepleted -= Die;
    }
}
