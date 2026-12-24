using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemDatabase", menuName = "RPG/Item Database")]
public class ItemDatabase : ScriptableObject
{
    public ItemData[] allItems;

    private Dictionary<string, ItemData> _lookup;

    public ItemData GetById(string itemId)
    {
        if (string.IsNullOrEmpty(itemId))
        {
            return null;
        }

        BuildLookup();
        return _lookup.TryGetValue(itemId, out ItemData item) ? item : null;
    }

    private void BuildLookup()
    {
        if (_lookup != null)
        {
            return;
        }

        _lookup = new Dictionary<string, ItemData>();

        foreach (ItemData item in allItems)
        {
            if (item == null || string.IsNullOrEmpty(item.itemId))
            {
                continue;
            }

            if (_lookup.ContainsKey(item.itemId))
            {
                Debug.LogError($"Duplicate item id found: {item.itemId}");
                continue;
            }

            _lookup.Add(item.itemId, item);
        }
    }
}