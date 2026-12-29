using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class WaveController : MonoBehaviour
{
    [SerializeField] private WaveControllerSO settings;
    [SerializeField] private Spawner spawner;
    [SerializeReference] private World world;
    [SerializeReference] private float _spawnTimer;
    [SerializeReference] private int _enemiesSpawned = 0;
    [SerializeReference] private int _enemyCount = 0;

    void Start()
    {
        if (settings != null)
        {
            _spawnTimer = settings.StartDelay;
        }
    }

    public void Init(World world)
    {
        this.world = world;
    }

    void Update()
    {
        if (_spawnTimer > 0)
            _spawnTimer -= Time.deltaTime;

        if (_spawnTimer <= 0 && _enemiesSpawned < settings.EnemyCount && _enemyCount < settings.ActiveEnemyCap)
        {
            SpawnEnemy();
            _enemiesSpawned++;
            _spawnTimer += settings.SpawnDelay;
        }
    }

    private void SpawnEnemy()
    {
        Rect area = Random.Range(0, 4) switch
        {
            0 => world.SpawnArea.Top,
            1 => world.SpawnArea.Bottom,
            2 => world.SpawnArea.Right,
            _ => world.SpawnArea.Left
        };

        Vector2 position = new Vector2(
            Random.Range(area.xMin, area.xMax),
            Random.Range(area.yMin, area.yMax)
            );
        
        spawner.Spawn(settings.EnemyTemplate, position, Quaternion.identity);
    }

    private void CountDeadEnemy(EnemyDeathEvent evt)
    {
        _enemyCount--;
    }

    private void CountSpawnedEnemy(EnemySpawnEvent evt)
    {
        _enemyCount++;
    }

    private void OnDisable()
    {
        Bus<EnemyDeathEvent>.OnEvent -= CountDeadEnemy;
        Bus<EnemySpawnEvent>.OnEvent -= CountSpawnedEnemy;
    }

    private void OnEnable()
    {
        Bus<EnemyDeathEvent>.OnEvent += CountDeadEnemy;
        Bus<EnemySpawnEvent>.OnEvent += CountSpawnedEnemy;
    }
}
