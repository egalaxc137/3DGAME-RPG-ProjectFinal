using UnityEngine;

[CreateAssetMenu(fileName = "NewConsumable", menuName = "RPG/Consumable Data")]
public class ConsumableData : ItemData
{
    [Header("Consumable")]
    [Min(1)] public int healAmount = 30;

    private void OnValidate()
    {
        itemType = ItemType.Consumable;
    }
}
