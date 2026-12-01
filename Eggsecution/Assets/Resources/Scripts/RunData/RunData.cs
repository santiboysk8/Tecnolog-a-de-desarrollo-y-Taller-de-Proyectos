using System;
using UnityEngine;

public static class RunData
{
    public static int CurrentZone = 0;
    public static int _coins = 0;

    public static event Action<int> OnCoinsChanged;

    public static void AddCoins(int amount)
    {
        _coins += amount;
        OnCoinsChanged?.Invoke(_coins);
    }

    public static bool SpendCoins(int amount)
    {
        if (_coins >= amount)
        {
            _coins -= amount;
            OnCoinsChanged?.Invoke(_coins);
            return true;
        }
        return false;
        
    }

    public static void ResetRun()
    {
        CurrentZone = 0;
        _coins = 0;
        OnCoinsChanged?.Invoke(_coins);
    }
}
