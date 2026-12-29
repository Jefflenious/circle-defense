using UnityEngine;

public struct EnemyDeathEvent : IEvent
{
    public Enemy DeadEnemy;

    public EnemyDeathEvent(Enemy dead)
    {
        DeadEnemy = dead;
    }
}
