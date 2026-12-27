using System;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    private ProjectileProperties _properties;

    private Movement _move;
    private Vector2 _direction;
    void Start()
    {
        _move = new LinearMovement(transform, _properties.moveSpeed, 0);
        _direction = new Vector2(0, 1);
    }

    public void Init(ProjectileSO source)
    {
        _properties = source.Resolve();
    }
    
    void Update()
    {
        _move.Move(_direction);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent(out IDamagable target))
        {
            target.TakeDamage(_properties.damage);
            Destroy(gameObject);
        }
    }
}
