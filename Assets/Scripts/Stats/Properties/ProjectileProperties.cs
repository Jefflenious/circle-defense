using UnityEngine;

[System.Serializable]
public class ProjectileProperties
{
    public ProjectileSO Template { get; }
    [Min(0.1f)] public float moveSpeed { get; }
    [Min(1f)] public float damage { get; }

    public ProjectileProperties(ProjectileSO source)
    {
        Template = source;
        moveSpeed = source.Speed;
        damage = source.Damage;
    }
}
