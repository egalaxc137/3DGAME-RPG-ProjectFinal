using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public const string LoadOnStartKey = "LoadOnStart";

    [Header("Player Systems")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Health playerHealth;
    [SerializeField] private CurrencyManager currency;
    [SerializeField] private LevelSystem levelSystem;
    [SerializeField] private CharacterStats stats;
    [SerializeField] private InventorySystem inventory;
    [SerializeField] private EquipmentManager equipment;
    [SerializeField] private WeaponUpgradeSystem weaponUpgrades;

    [Header("Data")]
    [SerializeField] private ItemDatabase itemDatabase;
    [SerializeField] private string fileName = "savegame.json";

    private string FilePath =>
        Path.Combine(Application.persistentDataPath, fileName);

    public bool HasSaveFile => File.Exists(FilePath);

    private void Start()
    {
        if (PlayerPrefs.GetInt(LoadOnStartKey, 0) != 1)
        {
            return;
        }

        PlayerPrefs.SetInt(LoadOnStartKey, 0);
        PlayerPrefs.Save();
        LoadGame();
    }

    public void SaveGame()
    {
        SaveData data = Capture();
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(FilePath, json);
        Debug.Log($"Game saved to {FilePath}");
    }

    public bool LoadGame()
    {
        if (!HasSaveFile)
        {
            Debug.LogWarning("No save file found");
            return false;
        }

        string json = File.ReadAllText(FilePath);
        SaveData data = JsonUtility.FromJson<SaveData>(json);

        if (data == null)
        {
            Debug.LogError("Save file could not be read");
            return false;
        }

        Apply(data);
        return true;
    }

    public void DeleteSave()
    {
        if (HasSaveFile)
        {
            File.Delete(FilePath);
        }
    }

    private SaveData Capture()
    {
        SaveData data = new SaveData
        {
            savedAtUtc = DateTime.UtcNow.ToString("o"),
            playerPosition = playerTransform.position,
            playerRotationY = playerTransform.eulerAngles.y,
            currentHealth = playerHealth.CurrentHealth,
            gold = currency.Gold,
            characterLevel = levelSystem.Level,
            currentExp = levelSystem.CurrentExp,
            healthUpgradeLevel = stats.HealthLevel,
            attackUpgradeLevel = stats.AttackLevel,
            defenseUpgradeLevel = stats.DefenseLevel,
            equippedWeaponId = equipment.EquippedWeapon == null
                ? string.Empty : equipment.EquippedWeapon.itemId
        };

        foreach (InventorySlot slot in inventory.Slots)
        {
            if (slot.IsEmpty) continue;

            data.items.Add(new SavedItem
            {
                itemId = slot.item.itemId,
                amount = slot.amount
            });
        }

        foreach (KeyValuePair<string, int> pair in
            weaponUpgrades.GetAllLevels())
        {
            data.weaponUpgrades.Add(new SavedUpgrade
            {
                itemId = pair.Key,
                level = pair.Value
            });
        }

        return data;
    }

    private void Apply(SaveData data)
    {
        levelSystem.SetProgress(data.characterLevel, data.currentExp);
        stats.SetUpgradeLevels(data.healthUpgradeLevel,
            data.attackUpgradeLevel, data.defenseUpgradeLevel);

        weaponUpgrades.ClearAllLevels();
        foreach (SavedUpgrade upgrade in data.weaponUpgrades)
        {
            weaponUpgrades.SetLevel(upgrade.itemId, upgrade.level);
        }

        inventory.ClearAll();
        foreach (SavedItem saved in data.items)
        {
            ItemData item = itemDatabase.GetById(saved.itemId);
            if (item == null)
            {
                Debug.LogWarning($"Unknown item id: {saved.itemId}");
                continue;
            }

            inventory.AddItem(item, saved.amount);
        }

        equipment.Unequip();
        if (!string.IsNullOrEmpty(data.equippedWeaponId))
        {
            ItemData weapon = itemDatabase.GetById(data.equippedWeaponId);
            if (weapon is WeaponData weaponData)
            {
                equipment.Equip(weaponData);
            }
        }

        currency.SetGold(data.gold);
        playerHealth.SetMaxHealth(stats.MaxHealth, false);
        playerHealth.SetCurrentHealth(data.currentHealth);
        MovePlayer(data);
    }

    private void MovePlayer(SaveData data)
    {
        CharacterController controller =
            playerTransform.GetComponent<CharacterController>();

        if (controller != null)
        {
            controller.enabled = false;
        }

        playerTransform.position = data.playerPosition;
        playerTransform.rotation =
            Quaternion.Euler(0f, data.playerRotationY, 0f);

        if (controller != null)
        {
            controller.enabled = true;
        }
    }
}