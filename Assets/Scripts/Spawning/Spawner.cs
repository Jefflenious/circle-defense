using UnityEngine;

public class Spawner : MonoBehaviour
{
    public void Spawn(UnitSO unitTemplate, Vector2 position, Quaternion rotation)
    {
        Unit spawned = Instantiate(unitTemplate.Prefab, position, rotation);
        spawned.Init(unitTemplate);
    }
}
