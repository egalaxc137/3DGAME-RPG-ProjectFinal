using System;
using System.Collections.Generic;
using UnityEngine;

public class WeaponUpgradeSystem : MonoBehaviour
{
    [SerializeField] private int maxLevel = 5;
    [SerializeField] private int baseCost = 80;
    [SerializeField] private float costMultiplier = 1.8f;
    [SerializeField] private int bonusPerLevel = 3;

    private readonly Dictionary<string, int> _levels = new Dictionary<string, int>();

    public int MaxLevel => maxLevel;

    public event Action OnUpgradeChanged;

    public int GetLevel(WeaponData weapon)
    {
        if (weapon == null)
        {
            return 0;
        }

        return _levels.TryGetValue(weapon.itemId, out int level) ? level : 0;
    }

    public int GetBonus(WeaponData weapon)
    {
        return GetLevel(weapon) * bonusPerLevel;
    }

    public bool IsMaxLevel(WeaponData weapon)
    {
        return GetLevel(weapon) >= maxLevel;
    }

    public int GetCost(WeaponData weapon)
    {
        int level = GetLevel(weapon);
        return Mathf.RoundToInt(baseCost * Mathf.Pow(costMultiplier, level));
    }

    public bool TryUpgrade(WeaponData weapon, CurrencyManager currency)
    {
        if (weapon == null || IsMaxLevel(weapon))
        {
            return false;
        }

        if (!currency.TrySpend(GetCost(weapon)))
        {
            return false;
        }

        _levels[weapon.itemId] = GetLevel(weapon) + 1;
        OnUpgradeChanged?.Invoke();
        return true;
    }
public IReadOnlyDictionary<string, int> GetAllLevels()
    {
        return _levels;
    }

    public void SetLevel(string itemId, int level)
    {
        if (string.IsNullOrEmpty(itemId)) return;

        _levels[itemId] = Mathf.Clamp(level, 0, maxLevel);
        OnUpgradeChanged?.Invoke();
    }

    public void ClearAllLevels()
    {
        _levels.Clear();
        OnUpgradeChanged?.Invoke();
    }
}