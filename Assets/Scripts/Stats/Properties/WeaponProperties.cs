using UnityEngine;

[System.Serializable]
public class WeaponProperties
{
    [field: SerializeField] public WeaponSO Template { get; private set; }
    [field: SerializeField] public ProjectileSO ProjectileTemplate { get; private set; }
    [field: SerializeField] public float FireRatePerSecond { get; private set; }

    public Projectile ProjectilePrefab => ProjectileTemplate.Prefab;
    
    public WeaponProperties(WeaponSO source)
    {
        Template = source;
        ProjectileTemplate = source.ProjectileTemplate;
        FireRatePerSecond = source.FireRate;
    }
}
