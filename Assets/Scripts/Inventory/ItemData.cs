using UnityEngine;

public enum ItemType
{
    Weapon,
    Consumable,
    Material
}

[CreateAssetMenu(fileName = "NewItem", menuName = "RPG/Item Data")]
public class ItemData : ScriptableObject
{
    [Header("Identity")]
    public string itemId = "item_new";
    public string displayName = "New Item";
    [TextArea(2, 4)]
    public string description;
    public Sprite icon;
    public Color iconTint = Color.white;
    public ItemType itemType = ItemType.Material;

    [Header("Stacking")]
    [Min(1)] public int maxStackSize = 10;

    [Header("Economy")]
    [Min(0)] public int buyPrice = 10;
    [Min(0)] public int sellPrice = 5;

    [Header("World")]
    public ItemPickup worldPrefab;
}
