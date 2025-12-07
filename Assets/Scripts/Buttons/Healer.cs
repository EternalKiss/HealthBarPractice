using System;
using UnityEngine;
using UnityEngine.UI;

public class Healer : MonoBehaviour
{
    [SerializeField] private Health _health;
    [SerializeField] private Button _buttonForHeal;
    [SerializeField] private float _healAmount = 20f;

    public event Action<float> Healed;

    private void OnEnable()
    {
        _buttonForHeal.onClick.AddListener(GetHeal);
    }

    private void OnDisable()
    {
        _buttonForHeal.onClick.RemoveListener(GetHeal);
    }

    public void Heal()
    {
        _health.SetValue(_healAmount);
    }

    private void GetHeal()
    {
        Healed?.Invoke(_healAmount);
    }
}
