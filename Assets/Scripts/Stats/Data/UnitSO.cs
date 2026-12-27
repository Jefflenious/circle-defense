using UnityEngine;

[CreateAssetMenu(fileName = "UnitSO", menuName = "Scriptable Objects/UnitSO")]
public class UnitSO : ScriptableObject
{
    [SerializeField, Range(0.1f, 10f)] private float maxMoveSpeed;
    [SerializeField, Range(0.1f, 2000f)] private float maxRotationSpeed;
    [SerializeField, Min(1f)] private float maxHealth;

    public float MaxMoveSpeed => maxMoveSpeed;
    public float MaxRotationSpeed => maxRotationSpeed;
    public float Health => maxHealth;
    
    public void Resolve() => new UnitProperties(this);
}
