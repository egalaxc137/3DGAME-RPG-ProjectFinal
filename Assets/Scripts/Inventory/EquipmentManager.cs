using System;
using UnityEngine;

public class EquipmentManager : MonoBehaviour
{
    [SerializeField] private Transform weaponSocket;
    [SerializeField] private DamageDealer weaponDealer;

    public WeaponData EquippedWeapon { get; private set; }

    public event Action<WeaponData> OnWeaponChanged;

    private GameObject _weaponInstance;

    public void Equip(WeaponData weapon)
    {
        if (weapon == null)
        {
            return;
        }

        Unequip();
        EquippedWeapon = weapon;

        if (weaponDealer != null)
        {
            weaponDealer.SetHitRadius(weapon.hitRadius);
        }

        if (weapon.equipPrefab != null)
        {
            _weaponInstance = Instantiate(weapon.equipPrefab, weaponSocket);
            _weaponInstance.transform.localPosition = Vector3.zero;
            _weaponInstance.transform.localRotation = Quaternion.identity;
        }

        OnWeaponChanged?.Invoke(weapon);
    }

    public void Unequip()
    {
        if (_weaponInstance != null)
        {
            Destroy(_weaponInstance);
            _weaponInstance = null;
        }

        if (weaponDealer != null)
        {
            weaponDealer.ResetHitRadius();
        }

        EquippedWeapon = null;
    }
}
