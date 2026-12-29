using UnityEngine;

[System.Serializable]
public class Health
{
    [field: SerializeField]
    private float maxHealth;
    [field: SerializeField]
    private float currentHealth;
    
    public event System.Action HealthDepleted;
    public event System.Action HealthChanged;
    public float Current() => currentHealth;
    public float Max() => maxHealth;
    public float Percent() => currentHealth / maxHealth;

    public Health(float maxHealth)
    {
        this.maxHealth = maxHealth;
        currentHealth = maxHealth;
    }
    
    public void ChangeHealth(float amount)
    {
        if (currentHealth == 0)
            return;
        
        if (amount + currentHealth > maxHealth)
            currentHealth = maxHealth;
        else if (amount + currentHealth <= 0f)
        {
            currentHealth = 0f;
            HealthDepleted?.Invoke();
        }
        else
        {
            currentHealth += amount;
        }
        
        HealthChanged?.Invoke();
    }
}
