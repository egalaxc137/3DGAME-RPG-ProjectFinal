using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatUpgradeUI : MonoBehaviour
{
    [System.Serializable]
    public class StatRow
    {
        public TextMeshProUGUI valueText;
        public TextMeshProUGUI levelText;
        public TextMeshProUGUI costText;
        public Button upgradeButton;
    }

    [Header("References")]
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private CharacterStats stats;
    [SerializeField] private CurrencyManager currency;
    [SerializeField] private TextMeshProUGUI goldText;

    [Header("Rows")]
    [SerializeField] private StatRow healthRow;
    [SerializeField] private StatRow attackRow;
    [SerializeField] private StatRow defenseRow;

    public void Open()
    {
        panelRoot.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Refresh();
    }

    public void Close()
    {
        panelRoot.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void OnUpgradeHealthClicked()
    {
        stats.TryUpgradeHealth(currency);
        Refresh();
    }

    public void OnUpgradeAttackClicked()
    {
        stats.TryUpgradeAttack(currency);
        Refresh();
    }

    public void OnUpgradeDefenseClicked()
    {
        stats.TryUpgradeDefense(currency);
        Refresh();
    }

    private void Refresh()
    {
        goldText.text = currency.Gold.ToString("N0");
        DrawRow(healthRow, stats.MaxHealth, stats.HealthLevel);
        DrawRow(attackRow, stats.TotalAttack, stats.AttackLevel);
        DrawRow(defenseRow, stats.TotalDefense, stats.DefenseLevel);
    }

    private void DrawRow(StatRow row, int currentValue, int level)
    {
        row.valueText.text = currentValue.ToString();
        row.levelText.text = $"Lv. {level} / {stats.MaxStatLevel}";

        if (level >= stats.MaxStatLevel)
        {
            row.costText.text = "MAX";
            row.upgradeButton.interactable = false;
            return;
        }

        int cost = stats.GetUpgradeCost(level);
        row.costText.text = cost.ToString("N0");
        row.upgradeButton.interactable = currency.CanAfford(cost);
    }
}