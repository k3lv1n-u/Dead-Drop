using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class Inventory : MonoBehaviour
{
    public static Inventory Instance;
    [SerializeField] private int _capacity = 20;
    [SerializeField]
    private List<InventorySlot> _slots = new List<InventorySlot>();

    public List<InventorySlot> Slots => _slots;
    public int Capacity => _capacity;

    public InventoryUI _inventoryUI;
    public List<Item> defaultItem;
    private void Awake()
    {
        Instance = this;
        InitializeEmptySlots();
        DontDestroyOnLoad(this);
        for(int i = 0; i < defaultItem.Count; i++)
        {
            AddItem(defaultItem[i]);
        }
    }
    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            _inventoryUI.Open();
        }
    }
    private void InitializeEmptySlots()
    {
        for (int i = 0; i < _capacity; i++)
        {
            _slots.Add(new InventorySlot());
        }
    }

    public bool AddItem(Item item, int amount = 1)
    {
        if (item == null || amount <= 0) return false;

        // For stackable items, try to add to existing stacks first
        if (item.isStackable)
        {
            var incompleteStacks = _slots.Where(s =>
                s.Item == item &&
                s.Amount < item.maxStack).ToList();

            // Distribute the new items across existing stacks
            foreach (var stack in incompleteStacks)
            {
                if (amount <= 0) break;

                int spaceInStack = item.maxStack - stack.Amount;
                int addToStack = Mathf.Min(spaceInStack, amount);

                stack.Amount += addToStack;
                amount -= addToStack;
            }
        }

        // If we still have items left, add to empty slots
        while (amount > 0)
        {
            var emptySlot = _slots.FirstOrDefault(s => s.Item == null);
            if (emptySlot == null)
            {
                Debug.LogWarning("Inventory full! Couldn't add all items.");
                //OnInventoryChanged?.Invoke();
                return false;
            }

            int addAmount = Mathf.Min(item.maxStack, amount);
            emptySlot.Item = item;
            emptySlot.Amount = addAmount;
            amount -= addAmount;
        }

        //OnInventoryChanged?.Invoke();
        return true;
    }

    public bool RemoveItem(Item item, int amount = 1)
    {
        if (item == null || amount <= 0) return false;

        var slotsWithItem = _slots.Where(slot => slot.Item != null && slot.Item.itemID == item.itemID)
                                 .OrderByDescending(slot => slot.Amount)
                                 .ToList();

        if (slotsWithItem.Sum(slot => slot.Amount) < amount) return false;

        int amountToRemove = amount;
        foreach (var slot in slotsWithItem)
        {
            if (amountToRemove <= 0) break;

            int removeFromSlot = Mathf.Min(amountToRemove, slot.Amount);
            slot.Amount -= removeFromSlot;
            amountToRemove -= removeFromSlot;

            if (slot.Amount <= 0)
            {
                slot.Item = null;
            }
        }

        return true;
    }

    public bool HasItem(Item item, int amount = 1)
    {
        if (item == null) return false;

        int total = 0;
        foreach (var slot in _slots)
        {
            if (slot.Item == item)
            {
                total += slot.Amount;
                if (total >= amount) return true;
            }
        }
        return false;
    }

    // New method to get total count of an item
    public int GetItemCount(Item item)
    {
        print(_slots.Where(s => s.Item == item).Sum(s => s.Amount));
        return _slots.Where(s => s.Item == item).Sum(s => s.Amount);
    }
}

[System.Serializable]
public class InventorySlot
{
    public Item Item;
    public int Amount;

    public InventorySlot() { }

    public InventorySlot(Item item, int amount)
    {
        Item = item;
        Amount = amount;
    }

    public void Clear()
    {
        Item = null;
        Amount = 0;
    }
}