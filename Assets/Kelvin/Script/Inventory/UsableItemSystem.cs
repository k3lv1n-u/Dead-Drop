using UnityEngine;
using System.Collections.Generic;

public class UsableItemSystem : MonoBehaviour
{
    [Header("Action Bar")]
    [SerializeField] private Transform _actionBarSlotsParent;
    [SerializeField] private ActionBarSlot _actionBarSlotPrefab;
    [SerializeField] private GameObject endLeft, endRight, separator;
    [SerializeField] private int _actionBarCapacity = 7;
    public static UsableItemSystem Instance;
    private Inventory _inventory;
    private List<ActionBarSlot> _actionBarSlots = new List<ActionBarSlot>();
    private int _selectedSlotIndex = -1;

    private void Awake()
    {
        InitializeActionBar();
        _inventory = Inventory.Instance;
        Instance = this;
    }

    private void InitializeActionBar()
    {
        var endleft = Instantiate(endLeft, _actionBarSlotsParent);
        for (int i = 0; i < _actionBarCapacity; i++)
        {
            var slot = Instantiate(_actionBarSlotPrefab, _actionBarSlotsParent);
            var _separator = Instantiate(separator, _actionBarSlotsParent);
            slot.Initialize(i, this);
            _actionBarSlots.Add(slot);
        }
        var endright = Instantiate(endRight, _actionBarSlotsParent);
    }

    public void AssignToActionBar(Item item, int inventorySlotIndex)
    {
        if (!item.isUsable) return;

        // Find first empty action bar slot
        var emptySlot = _actionBarSlots.Find(s => s.AssignedItem == null);
        if (emptySlot != null)
        {
            emptySlot.AssignItem(item, inventorySlotIndex);
        }
        else
        {
            Debug.Log("Action bar is full!");
        }
    }

    public void SelectActionBarSlot(int slotIndex)
    {
        // Deselect current
        if (_selectedSlotIndex >= 0 && _selectedSlotIndex < _actionBarSlots.Count)
        {
            _actionBarSlots[_selectedSlotIndex].SetSelected(false);
        }

        // Select new
        _selectedSlotIndex = slotIndex;
        if (_selectedSlotIndex >= 0)
        {
            _actionBarSlots[_selectedSlotIndex].SetSelected(true);
            UseSelectedItem();
        }
    }
    public Inventory GetInventory()
    {
        print(_inventory);
        return _inventory;
    }
    private void UseSelectedItem()
    {
        if (_selectedSlotIndex < 0) return;

        var slot = _actionBarSlots[_selectedSlotIndex];
        if (slot.AssignedItem != null)
        {
            slot.AssignedItem.Use(this);

            // Handle consumables
            if (slot.AssignedItem.isConsumable)
            {
                _inventory.RemoveItem(slot.AssignedItem, 1);

                // If last item removed, clear slot
                if (!_inventory.HasItem(slot.AssignedItem))
                {
                    slot.Clear();
                }
            }
        }
    }

    public void ClearActionBarSlot(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < _actionBarSlots.Count)
        {
            _actionBarSlots[slotIndex].Clear();
        }
    }

    // Called from inventory UI when "Use" is clicked
    public void OnUseItemFromInventory(Item item, int inventorySlotIndex)
    {
        AssignToActionBar(item, inventorySlotIndex);
    }
    public bool IsItemInActionBar(Item item)
    {
        return _actionBarSlots.Exists(s => s.AssignedItem == item);
    }
    public void UnlockSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= _actionBarSlots.Count) return;

        var slot = _actionBarSlots[slotIndex];
        if (slot.AssignedItem != null)
        {
            slot.Clear();
            Debug.Log($"Unlocked slot {slotIndex}");
        }
    }
}