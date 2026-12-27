using UnityEngine;

[System.Serializable]
public class UnitProperties
{
    public UnitSO Template;
    public float MaxMoveSpeed;
    public float MaxRotationSpeed;
    public Health Health;

    public UnitProperties(UnitSO source)
    {
        Template = source;
        MaxMoveSpeed = source.MaxMoveSpeed;
        MaxRotationSpeed = source.MaxRotationSpeed;
        Health = new Health(source.Health);
    }
}
