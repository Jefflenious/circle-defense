using UnityEngine;

[CreateAssetMenu(fileName = "BaseUnit", menuName = "Units")]
public class UnitSO : ScriptableObject
{
    [SerializeField, Range(0.1f, 10f)] private float maxMoveSpeed;
    [SerializeField, Range(0.1f, 2000f)] private float maxRotationSpeed;
    [SerializeField, Min(1f)] private float maxHealth;
    [SerializeField] private GameObject prefab;

    public float MaxMoveSpeed => maxMoveSpeed;
    public float MaxRotationSpeed => maxRotationSpeed;
    public float Health => maxHealth;
    public GameObject Prefab => prefab;
    
    public UnitProperties Resolve() => new UnitProperties(this);
}
