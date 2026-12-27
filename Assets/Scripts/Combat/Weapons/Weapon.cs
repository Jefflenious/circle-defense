using Unity.VisualScripting;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] private WeaponSO weaponTemplate;
    [SerializeReference] private WeaponProperties weaponProperties;

    private Transform _owner;
    private float _fireTimer;
    private bool _isTriggerHeld = false;
    
    public void Init(Transform owner)
    {
        _owner = owner;
    }

    private void Awake()
    {
        if (weaponTemplate != null)
           weaponProperties = weaponTemplate.Resolve();
    }

    private void Start()
    {
        _fireTimer += 1 / weaponProperties.FireRatePerSecond;
    }

    public void HoldTrigger() => _isTriggerHeld = true;

    private void Update()
    {
        if (_owner != null)
            AimWeapon();
        
        if (_fireTimer > 0f)
        {
            _fireTimer -= Time.deltaTime;
        }

        else if (_isTriggerHeld && _fireTimer <= 0f)
        {
            FireWeapon();
            _fireTimer += 1 / weaponProperties.FireRatePerSecond;
        }
    }

    private void AimWeapon()
    {
        transform.rotation = _owner.rotation;
    }

    private void FireWeapon()
    {
        GameObject spawnedProjectile = Instantiate(weaponProperties.ProjectilePrefab, transform.position, transform.rotation);
        spawnedProjectile.GetComponent<Projectile>().Init(weaponProperties.ProjectileTemplate);
    }
}
