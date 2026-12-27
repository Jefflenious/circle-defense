using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private UnitSO enemy;
    [SerializeField] private float spawnDelay;
    [SerializeField] private float enemyCap;

    private float spawnTimer;

    void Start()
    {
        spawnTimer = spawnDelay;
    }

    void Update()
    {
        if (spawnTimer > 0)
        {
            spawnTimer -= Time.deltaTime;
        }

        if (spawnTimer <= 0)
        {
            SpawnEnemy();
            spawnTimer = spawnDelay;
        }
    }

    void SpawnEnemy()
    {
        GameObject spawnedEnemy = Instantiate(enemy.Prefab, transform.position, Quaternion.identity);
        spawnedEnemy.GetComponent<Enemy>().Init(enemy);
    }
}
