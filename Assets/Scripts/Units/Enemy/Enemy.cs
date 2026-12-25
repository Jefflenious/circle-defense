using UnityEngine;

public class Enemy : Unit
{
    private Target target;
    private Vector2 _movementPrompt;

    protected override void Start()
    {
        base.Start();
        AssignPlayerTarget();
    }
    
    private void Update()
    {
        MoveTowardsTarget();
    }

    private void AssignPlayerTarget()
    {
        target = new Target(GameManager.GetPlayer());
    }

    private void MoveTowardsTarget()
    {
        Vector2 targetPosition = target.Position;
    }
}
