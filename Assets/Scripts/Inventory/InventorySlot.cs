using System;

[Serializable]
public class InventorySlot
{
    public ItemData item;
    public int amount;

    public bool IsEmpty => item == null || amount <= 0;

    public bool CanAccept(ItemData other)
    {
        return !IsEmpty && item == other && amount < item.maxStackSize;
    }

    public void Clear()
    {
        item = null;
        amount = 0;
    }
}
