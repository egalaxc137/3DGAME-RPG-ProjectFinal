using UnityEngine;

[CreateAssetMenu(fileName = "NewWeapon", menuName = "RPG/Weapon Data")]
public class WeaponData : ItemData
{
    [Header("Weapon")]
    [Min(0)] public int attackPower = 5;
    public float hitRadius = 0.6f;
    public GameObject equipPrefab;

    private void OnValidate()
    {
        itemType = ItemType.Weapon;
        maxStackSize = 1;
    }
}