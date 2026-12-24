using System;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private GameObject hitEffectPrefab;
    [SerializeField] private CharacterStats stats;

    public int MaxHealth => maxHealth;
    public int CurrentHealth { get; private set; }
    public bool IsDead => CurrentHealth <= 0;

    public event Action<int, int> OnHealthChanged;
    public event Action<Vector3> OnDamaged;
    public event Action OnDeath;

    private void Awake()
    {
        CurrentHealth = maxHealth;
    }

    public void TakeDamage(int amount, Vector3 hitPoint)
    {
        if (IsDead)
        {
            return;
        }

        int finalDamage = stats != null
            ? CharacterStats.CalculateDamage(amount, stats.TotalDefense)
            : amount;

        CurrentHealth = Mathf.Clamp(CurrentHealth - finalDamage, 0, maxHealth);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
        OnDamaged?.Invoke(hitPoint);

        if (hitEffectPrefab != null)
        {
            Instantiate(hitEffectPrefab, hitPoint, Quaternion.identity);
        }

        if (IsDead)
        {
            OnDeath?.Invoke();
        }
    }

    public void Heal(int amount)
    {
        if (IsDead)
        {
            return;
        }

        CurrentHealth = Mathf.Clamp(CurrentHealth + amount, 0, maxHealth);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    public void SetMaxHealth(int newMax, bool healDifference)
    {
        int difference = newMax - maxHealth;
        maxHealth = Mathf.Max(1, newMax);

        if (healDifference && difference > 0)
        {
            CurrentHealth = Mathf.Clamp(CurrentHealth + difference, 0, maxHealth);
        }
        else
        {
            CurrentHealth = Mathf.Clamp(CurrentHealth, 0, maxHealth);
        }

        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    public void SetCurrentHealth(int value)
    {
        CurrentHealth = Mathf.Clamp(value, 0, maxHealth);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }
}