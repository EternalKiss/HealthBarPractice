using TMPro;
using UnityEngine;

public class HealthText : MonoBehaviour
{
    [SerializeField] private Health _playerHealth;
    [SerializeField] private TextMeshProUGUI _viewer;

    private void Awake()
    {
        _viewer.text = $"{_playerHealth.CurrentHealth} / {_playerHealth.MaxHealth}";
    }

    private void OnEnable()
    {
        _playerHealth.HealthChanged += SetValue;
    }

    private void SetValue()
    {
        _viewer.text = $"{_playerHealth.CurrentHealth} / { _playerHealth.MaxHealth}";
    }
}
