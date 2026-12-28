using UnityEngine;

[CreateAssetMenu(fileName = "WaveControllerSO", menuName = "Scriptable Objects/WaveControllerSO")]
public class WaveControllerSO : ScriptableObject
{
    [Header("Wave Settings")] 
    [SerializeField] private UnitSO enemyTemplate;
    [SerializeField] private int enemyCount = 40;
    [SerializeField] private int activeEnemyCap = 10;
    [SerializeField] private float spawnDelay = 1.2f;
    [SerializeField] private float startDelay = 5f;

    public UnitSO EnemyTemplate => enemyTemplate;
    public int EnemyCount => enemyCount;
    public int ActiveEnemyCap => activeEnemyCap;
    public float SpawnDelay => spawnDelay;
    public float StartDelay => startDelay;
}
