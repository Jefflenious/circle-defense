using System;
using UnityEngine;

public class Projectile : MonoBehaviour
{ 
    [SerializeField, Min(0.1f)] private float moveSpeed;
    [SerializeField, Min(1)] private float damage;

    private Movement _move;
    private Vector2 _direction;
    void Start()
    {
        _move = new LinearMovement(transform, moveSpeed, 0);
        _direction = new Vector2(0, 1);
    }
    
    void Update()
    {
        _move.Move(_direction);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent(out IDamagable target))
        {
            target.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
