using System;
using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    [SerializeField] private int startingGold = 50;

    public int Gold { get; private set; }

    public event Action<int> OnGoldChanged;

    private void Awake()
    {
        Gold = startingGold;
    }

    private void Start()
    {
        OnGoldChanged?.Invoke(Gold);
    }

    public void Add(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        Gold += amount;
        OnGoldChanged?.Invoke(Gold);
    }

    public bool CanAfford(int amount)
    {
        return Gold >= amount;
    }

    public bool TrySpend(int amount)
    {
        if (amount <= 0 || Gold < amount)
        {
            return false;
        }

        Gold -= amount;
        OnGoldChanged?.Invoke(Gold);
        return true;
    }
    public void SetGold(int amount)
    {
        Gold = Mathf.Max(0, amount);
        OnGoldChanged?.Invoke(Gold);
    }
}