using System;
using UnityEngine;
using UnityEngine.UI;

public class DamageDealer : Buttons
{
    [SerializeField] private Button _buttonForDamage;
    [SerializeField] private float _damage;

    public event Action<float> DamageCompleted;

    private void OnEnable()
    {
        _buttonForDamage.onClick.AddListener(OnButtonClick);
    }

    private void OnDisable()
    {
        _buttonForDamage.onClick.RemoveListener(OnButtonClick);
    }

    protected override void OnButtonClick()
    {
        DamageCompleted?.Invoke(_damage);
    }
}
