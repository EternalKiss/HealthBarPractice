using System;
using UnityEngine;

public class Health : MonoBehaviour 
{
    [SerializeField] private float _maxHealth;

    private float _currentHealth;

    public float MaxHealth => _maxHealth;
    public float CurrentHealth => _currentHealth;

    public event Action HealthChanged;

    private void Awake()
    {
        _currentHealth = _maxHealth;
    }

    public void SetValue(float value)
    {
        _currentHealth = Mathf.Clamp(value, 0f, _maxHealth);
        Debug.Log(_currentHealth);
        HealthChange(); 
    }

    private void HealthChange()
    {
        HealthChanged?.Invoke();
    }
}
