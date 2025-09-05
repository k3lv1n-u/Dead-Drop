using UnityEngine;
using System;
using Unity.VisualScripting;

public class CurrencySystem : MonoBehaviour
{
    [SerializeField] private float _currentGold = 100f; // Starting money
    [SerializeField] private float _maxGold = 999999f; // Maximum money cap
    public static CurrencySystem Instance;
    public void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(this);
    }
    public float CurrentGold => _currentGold;

    // Events for UI updates
    public event Action<float> OnGoldChanged;

    // Basic currency operations
    public bool CanAfford(float amount)
    {
        return _currentGold >= amount;
    }

    public bool Add(float amount)
    {
        if (amount <= 0) return false;

        _currentGold = Mathf.Min(_currentGold + amount, _maxGold);
        OnGoldChanged?.Invoke(_currentGold);
        return true;
    }

    public bool Spend(float amount)
    {
        if (amount <= 0) return false;
        if (!CanAfford(amount)) return false;

        _currentGold -= amount;
        OnGoldChanged?.Invoke(_currentGold);
        return true;
    }

    // For saving/loading
    public void SetGold(float amount)
    {
        _currentGold = Mathf.Clamp(amount, 0, _maxGold);
        OnGoldChanged?.Invoke(_currentGold);
    }

    // Advanced economic features
    public bool TransferTo(CurrencySystem recipient, float amount)
    {
        if (!CanAfford(amount)) return false;
        if (recipient == null) return false;

        if (Spend(amount))
        {
            return recipient.Add(amount);
        }
        return false;
    }

    public string GetGoldString()
    {
        if (_currentGold >= 1000)
        {
            return (_currentGold / 1000).ToString("F1") + "k";
        }
        return _currentGold.ToString("F0");
    }
}