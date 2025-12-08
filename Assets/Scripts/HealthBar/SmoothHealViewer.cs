using System.Collections;
using UnityEngine;

public class SmoothHealViewer : HealthViewer
{
    [SerializeField] private float _smoothSpeed = 2f;

    private IEnumerator _smoothChangeCoroutine;

    private void OnDisable()
    {
        if (_smoothChangeCoroutine != null)
        {
            StopCoroutine(_smoothChangeCoroutine);
        }
    }

    protected override void SetValue(float health, float maxHealth)
    {
        if (_smoothChangeCoroutine != null)
        {
            StopCoroutine(_smoothChangeCoroutine);
        }

        _smoothChangeCoroutine = SmoothChangeRoutine(health / maxHealth);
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
