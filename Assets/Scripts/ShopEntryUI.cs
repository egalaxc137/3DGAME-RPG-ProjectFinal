using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopEntryUI : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private Button actionButton;
    [SerializeField] private TextMeshProUGUI actionLabel;

    public void Bind(ItemData item, int price, string label,
        bool interactable, Action onClicked)
    {
        iconImage.sprite = item.icon;
        iconImage.color = item.iconTint;
        nameText.text = item.displayName;
        priceText.text = price.ToString("N0");
        actionLabel.text = label;
        actionButton.interactable = interactable;
        actionButton.onClick.RemoveAllListeners();
        actionButton.onClick.AddListener(() => onClicked());
    }
}