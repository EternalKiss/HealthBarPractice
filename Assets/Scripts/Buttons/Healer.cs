using System;
using UnityEngine;
using UnityEngine.UI;

public class Healer : Buttons
{
    [SerializeField] private Button _buttonForHeal;
    [SerializeField] private float _healAmount = 20f;

    public event Action<float> Healed;

    private void OnEnable()
    {
        _buttonForHeal.onClick.AddListener(OnButtonClick);
    }

    private void OnDisable()
    {
        _buttonForHeal.onClick.RemoveListener(OnButtonClick);
    }

    protected override void OnButtonClick()
    {
        Healed?.Invoke(_healAmount);
    }
}
