using TMPro;
using UnityEngine;

public class GoldDisplayUI : MonoBehaviour
{
    [SerializeField] private CurrencyManager currency;
    [SerializeField] private TextMeshProUGUI goldText;

    private void OnEnable()
    {
        currency.OnGoldChanged += UpdateLabel;
    }

    private void OnDisable()
    {
        currency.OnGoldChanged -= UpdateLabel;
    }

    private void UpdateLabel(int amount)
    {
        goldText.text = amount.ToString("N0");
    }
}