using UnityEngine;

[CreateAssetMenu(fileName = "WorldSO", menuName = "Scriptable Objects/WorldSO")]
public class WorldSO : ScriptableObject
{
    [SerializeField] private Vector2 minimumWorldSize = new Vector2(16f, 9f);
    [SerializeField] private Vector2 maximumWorldSize = new Vector2(24f, 13.5f);
    [SerializeField] private float outOfBoundsPadding = 0f;
    [SerializeField] private float spawnAreaThickness = 2f;
    
    public Vector2 MinimumWorldSize => minimumWorldSize;
    public Vector2 MaximumWorldSize => maximumWorldSize;
    public float OutOfBoundsPadding => outOfBoundsPadding;
    public float SpawnAreaThickness => spawnAreaThickness;
}
