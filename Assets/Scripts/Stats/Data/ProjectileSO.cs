using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileSO", menuName = "Scriptable Objects/ProjectileSO")]
public class ProjectileSO : ScriptableObject
{
    [SerializeField, Min(0.1f)] private float projectileSpeed;
    [SerializeField, Min(1f)] private float projectileDamage;
    [SerializeField] private Projectile projectilePrefab;
    
    public float Speed => projectileSpeed;
    public float Damage => projectileDamage;
    public Projectile Prefab => projectilePrefab;

    public ProjectileProperties Resolve() => new ProjectileProperties(this);
}
