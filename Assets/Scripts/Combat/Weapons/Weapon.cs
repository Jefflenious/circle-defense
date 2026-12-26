using Unity.VisualScripting;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField, Range(0.1f, 200f)] private float fireRatePerSecond = 1f;

    private Transform _owner;
    private float _fireTimer;
    private bool _isTriggerHeld = false;
    
    public void Init(Transform owner)
    {
        _owner = owner;
    }

    private void Start()
    {
        _fireTimer += 1 / fireRatePerSecond;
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
            _fireTimer += 1 / fireRatePerSecond;
        }
    }

    private void AimWeapon()
    {
        transform.rotation = _owner.rotation;
    }

    private void FireWeapon()
    {
        Instantiate(projectilePrefab, transform.position, transform.rotation);
    }
}
