using System;
using UnityEngine;
using UnityEngine.UI;

public class DamageDealer : MonoBehaviour
{
    [SerializeField] private Health _health;
    [SerializeField] private Button _buttonForDamage;
    [SerializeField] private float _damage;

    public event Action<float> DamageCompleted;

    private void OnEnable()
    {
        _buttonForDamage.onClick.AddListener(DamageComplete);
    }

    private void DamageComplete()
    {
        DamageCompleted?.Invoke(_damage);
    }
}
