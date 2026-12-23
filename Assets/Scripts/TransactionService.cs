using UnityEngine;

public class TransactionService : MonoBehaviour
{
    [SerializeField] private InventorySystem inventory;
    [SerializeField] private CurrencyManager currency;

    public string LastMessage { get; private set; }

    public bool TryBuy(ItemData item, int price)
    {
        if (item == null)
        {
            return false;
        }

        if (!currency.CanAfford(price))
        {
            LastMessage = "Not enough gold";
            return false;
        }

        if (!inventory.HasSpaceFor(item))
        {
            LastMessage = "Inventory is full";
            return false;
        }

        currency.TrySpend(price);
        inventory.AddItem(item);
        LastMessage = $"Bought {item.displayName}";
        return true;
    }

    public bool TrySell(ItemData item, int amount = 1)
    {
        if (item == null)
        {
            return false;
        }

        if (inventory.CountOf(item) < amount)
        {
            LastMessage = "You do not have that item";
            return false;
        }

        inventory.RemoveItem(item, amount);
        currency.Add(item.sellPrice * amount);
        LastMessage = $"Sold {item.displayName}";
        return true;
    }
}
