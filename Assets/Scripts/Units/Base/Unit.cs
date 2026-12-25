using System;
using UnityEngine;

public abstract class Unit : MonoBehaviour, IDamagable
{
    [Header("Stats")]
    [SerializeField, Min(0f)] protected float moveSpeed = 20f;
    [SerializeField, Min(0f)] protected float rotationSpeed = 320f;
    [SerializeField] private float startingHealth;
    
    private Movement _movement;
    [SerializeField] private Health _health;

    protected virtual void Start()
    {
        _health = new Health(startingHealth);
        _movement = new Movement(transform, moveSpeed, rotationSpeed);
        _health.HealthDepleted += Die;
    }

    protected void Move(Vector2 direction)
    {
        _movement.Move(direction);
    }

    public void TakeDamage(float amount)
    {
        _health.ChangeHealth(-amount);
    }

    private void Die()
    {
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        _health.HealthDepleted -= Die;
    }
}
