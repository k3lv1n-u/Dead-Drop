using UnityEngine;

[System.Serializable]
public class ItemAmount
{
    [SerializeField] private Item _item;
    [SerializeField] private int _amount = 1;

    public Item Item => _item;
    public int Amount => _amount;

    // Constructor for easy creation
    public ItemAmount(Item item, int amount)
    {
        _item = item;
        _amount = amount;
    }

    // Validates the ItemAmount configuration
    public bool IsValid()
    {
        if (_item == null)
        {
            Debug.LogError("ItemAmount has no item assigned!");
            return false;
        }

        if (_amount < 1)
        {
            Debug.LogWarning($"ItemAmount for {_item.name} has amount less than 1: {_amount}");
            return false;
        }

        return true;
    }

    // Editor-only validation (called from custom editor scripts)
#if UNITY_EDITOR
    public void OnValidate()
    {
        if (_item != null && _item.maxStack > 0 && _amount > _item.maxStack)
        {
            Debug.LogWarning($"Amount {_amount} exceeds max stack size {_item.maxStack} for {_item.name}. Clamping to max stack.");
            _amount = _item.maxStack;
        }
    }
#endif

    // Operator overloads for easier comparison
    public static bool operator ==(ItemAmount a, ItemAmount b)
    {
        if (ReferenceEquals(a, null))
        {
            return ReferenceEquals(b, null);
        }
        return a.Equals(b);
    }

    public static bool operator !=(ItemAmount a, ItemAmount b)
    {
        return !(a == b);
    }

    public override bool Equals(object obj)
    {
        if (obj is ItemAmount other)
        {
            return _item == other._item && _amount == other._amount;
        }
        return false;
    }

    public override int GetHashCode()
    {
        unchecked
        {
            return ((_item != null ? _item.GetHashCode() : 0) * 397) ^ _amount;
        }
    }

    // Utility methods
    public bool IsSameItem(ItemAmount other)
    {
        return other != null && _item == other._item;
    }

    public ItemAmount GetCopy()
    {
        return new ItemAmount(_item, _amount);
    }

    public override string ToString()
    {
        return $"{_amount} {(_item != null ? _item.displayName : "NULL")}";
    }

    // Builder pattern for fluent API
    public ItemAmount WithAmount(int newAmount)
    {
        return new ItemAmount(_item, newAmount);
    }
}