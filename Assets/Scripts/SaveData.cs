using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SavedItem
{
    public string itemId;
    public int amount;
}

[Serializable]
public class SavedUpgrade
{
    public string itemId;
    public int level;
}

[Serializable]
public class SaveData
{
    public string savedAtUtc;
    public Vector3 playerPosition;
    public float playerRotationY;
    public int currentHealth;
    public int gold;
    public int characterLevel = 1;
    public int currentExp;
    public int healthUpgradeLevel;
    public int attackUpgradeLevel;
    public int defenseUpgradeLevel;
    public string equippedWeaponId;
    public List<SavedItem> items = new List<SavedItem>();
    public List<SavedUpgrade> weaponUpgrades = new List<SavedUpgrade>();
}
