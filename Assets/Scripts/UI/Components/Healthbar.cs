using System;
using UnityEngine;
using UnityEngine.UI;

public class Healthbar : MonoBehaviour, IUIElement<Health>
{
    private Health _health;
    [SerializeField] private Image _img;

    private void Awake()
    {
        _img = GetComponent<Image>();
    }

    public void EnableFor(Health health)
    {
        if (gameObject.activeInHierarchy && _health != null)
            _health.HealthChanged -= UpdateHealthbar;
        
        _health = health;
        _health.HealthChanged += UpdateHealthbar;
        gameObject.SetActive(true);
        UpdateHealthbar();
    }

    public void Disable()
    {
        if (_health == null)
            return;
        
        _health.HealthChanged -= UpdateHealthbar;
        _health = null;
        gameObject.SetActive(false);
    }

    private void UpdateHealthbar()
    {
        if (_health == null)
            return;
        
        _img.fillAmount = _health.Percent();
    }
}
