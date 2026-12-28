using UnityEngine;

[CreateAssetMenu(fileName = "WeaponSO", menuName = "Scriptable Objects/WeaponSO")]
public class WeaponSO : ScriptableObject
{
    [SerializeField] private float fireRate = 1f;
    [SerializeField] private ProjectileSO projectileTemplate;
    
    public float FireRate => fireRate;
    public ProjectileSO ProjectileTemplate => projectileTemplate;
    
    public WeaponProperties Resolve() => new WeaponProperties(this);
}
