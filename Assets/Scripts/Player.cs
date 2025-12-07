using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private DamageDealer _dealDamage;
    [SerializeField] private Health _health;
    [SerializeField] private Healer _healer;

    private void OnEnable()
    {
        _dealDamage.DamageCompleted += TakeDamage;
        _healer.Healed += ApplyHeal;
    }

    public void TakeDamage(float damage)
    {
        _health.SetValue(_health.CurrentHealth - damage);
    }

    public void ApplyHeal(float heal)
    {
        _health.SetValue(_health.CurrentHealth + heal);
    }
}
