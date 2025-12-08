using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private DamageDealer _damageDealer;
    [SerializeField] private Healer _healer;

    private float _maxHealth = 100f;
    private float _currentHealth = 100f;

    public event Action<float, float> HealthChanged;

    private void OnEnable()
    {
        _damageDealer.DamageCompleted += TakeDamage;
        _healer.Healed += Heal;
    }

    private void Heal(float heal)
    {
        if(heal > 0)
        {
            _currentHealth += heal;
            _currentHealth = CheckValidHealth();
        }

        HealthChanged?.Invoke(_currentHealth, _maxHealth);
    }

    private void TakeDamage(float damage)
    {
        if(damage > 0)
        {
            _currentHealth -= damage;
            _currentHealth = CheckValidHealth();
        }

        HealthChanged?.Invoke(_currentHealth, _maxHealth);
    }

    private float CheckValidHealth()
    {
        if (_currentHealth > _maxHealth)
        {
            return _maxHealth;
        }
        
        if(_currentHealth < 0)
        {
            return 0;
        }

        return _currentHealth;
    }
}
