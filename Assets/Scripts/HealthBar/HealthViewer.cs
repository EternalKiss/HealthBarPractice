using UnityEngine;
using UnityEngine.UI;

public class HealthViewer : MonoBehaviour
{
    [SerializeField] private Health _playerHealth;
    [SerializeField] private Image _healthBar;

    private void OnEnable()
    {
        _playerHealth.HealthChanged += SetValue;
    }

    private void SetValue()
    {
        _healthBar.fillAmount = _playerHealth.CurrentHealth / _playerHealth.MaxHealth;
    }
}
