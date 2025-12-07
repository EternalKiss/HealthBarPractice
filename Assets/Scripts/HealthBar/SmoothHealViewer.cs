using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SmoothHealViewer : MonoBehaviour
{
    [SerializeField] private Health _playerHealth;
    [SerializeField] private Image _healthBar;
    [SerializeField] private float _smoothSpeed = 2f;

    private IEnumerator _smoothChangeCoroutine;

    private void OnEnable()
    {
        _playerHealth.HealthChanged += OnHealthChanged;
        _healthBar.fillAmount = _playerHealth.CurrentHealth / _playerHealth.MaxHealth;
    }

    private void OnDisable()
    {
        _playerHealth.HealthChanged -= OnHealthChanged;

        if (_smoothChangeCoroutine != null)
        {
            StopCoroutine(_smoothChangeCoroutine);
        }
    }

    private void OnHealthChanged()
    {
        if (_smoothChangeCoroutine != null)
        {
            StopCoroutine(_smoothChangeCoroutine);
        }

        _smoothChangeCoroutine = SmoothChangeRoutine(_playerHealth.CurrentHealth / _playerHealth.MaxHealth);
        StartCoroutine(_smoothChangeCoroutine);
    }

    private IEnumerator SmoothChangeRoutine(float targetFillAmount)
    {
        while (!Mathf.Approximately(_healthBar.fillAmount, targetFillAmount))
        {
            _healthBar.fillAmount = Mathf.MoveTowards(_healthBar.fillAmount, targetFillAmount, _smoothSpeed * Time.deltaTime);

            yield return null;
        }

        _healthBar.fillAmount = targetFillAmount;
        _smoothChangeCoroutine = null;
    }
}
