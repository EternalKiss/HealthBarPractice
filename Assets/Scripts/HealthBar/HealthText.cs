using TMPro;
using UnityEngine;

public class HealthText : HealthBarViewer
{
    [SerializeField] private TextMeshProUGUI _viewer;

    protected override void SetValue(float health, float maxHealth)
    {
        _viewer.text = $"{health} / {maxHealth}";
    }
}
