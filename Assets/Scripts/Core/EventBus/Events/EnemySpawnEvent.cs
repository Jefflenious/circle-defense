using UnityEngine;

public struct EnemySpawnEvent : IEvent
{
    public Enemy SpawnedEnemy;

    public EnemySpawnEvent(Enemy spawned)
    {
        SpawnedEnemy = spawned;
    }
}
