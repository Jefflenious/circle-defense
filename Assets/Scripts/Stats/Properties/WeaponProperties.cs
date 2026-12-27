using UnityEngine;

[System.Serializable]
public class WeaponProperties
{
    public WeaponSO Template { get; }
    public ProjectileSO projectileTemplate { get; }
    [Range(0.1f, 20f)] public float fireRatePerSecond { get; }

    public GameObject projectilePrefab => projectileTemplate.Prefab;
    
    public WeaponProperties(WeaponSO source)
    {
        Template = source;
        projectileTemplate = source.ProjectileTemplate;
        fireRatePerSecond = source.FireRate;
    }
}
