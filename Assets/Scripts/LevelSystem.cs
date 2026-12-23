using System;
using UnityEngine;

public class LevelSystem : MonoBehaviour
{
    [SerializeField] private int baseExpToLevel = 100;
    [SerializeField] private float expGrowth = 1.35f;
    [SerializeField] private int maxLevel = 20;

    public int Level { get; private set; } = 1;
    public int CurrentExp { get; private set; }
    public int ExpToNextLevel => CalculateExpForLevel(Level);
    public int MaxLevel => maxLevel;

    public event Action<int, int> OnExpChanged;
    public event Action<int> OnLevelUp;

    public int CalculateExpForLevel(int level)
    {
        return Mathf.RoundToInt(
            baseExpToLevel * Mathf.Pow(expGrowth, level - 1));
    }

    public void AddExp(int amount)
    {
        if (amount <= 0 || Level >= maxLevel)
        {
            return;
        }

        CurrentExp += amount;

        while (Level < maxLevel && CurrentExp >= ExpToNextLevel)
        {
            CurrentExp -= ExpToNextLevel;
            Level++;
            OnLevelUp?.Invoke(Level);
        }

        if (Level >= maxLevel)
        {
            CurrentExp = 0;
        }

        OnExpChanged?.Invoke(CurrentExp, ExpToNextLevel);
    }

    public void SetProgress(int level, int exp)
    {
        Level = Mathf.Clamp(level, 1, maxLevel);
        CurrentExp = Mathf.Max(0, exp);
        OnExpChanged?.Invoke(CurrentExp, ExpToNextLevel);
    }
}
