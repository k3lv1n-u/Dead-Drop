using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ActionBarSlot : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image _icon;
    [SerializeField] private Image _selectionBorder;
    [SerializeField] private Text _keybindText;
    [SerializeField] private Text _amountText;
    [SerializeField] private GameObject _unlockButton;

    public Item AssignedItem { get; private set; }
    public int InventorySlotIndex { get; private set; } = -1;

    private UsableItemSystem _system;
    private int _slotIndex;

    public void Initialize(int index, UsableItemSystem system)
    {
        _slotIndex = index;
        _system = system;
        _keybindText.text = (index + 1).ToString();
        _unlockButton.SetActive(false);
        Clear();
    }

    public void AssignItem(Item item, int inventorySlotIndex)
    {
        AssignedItem = item;
        InventorySlotIndex = inventorySlotIndex;
        _icon.sprite = item.icon;
        _icon.color = Color.white;
        _unlockButton.SetActive(false);
        UpdateAmountText();
    }

    public void Clear()
    {
        AssignedItem = null;
        InventorySlotIndex = -1;
        _icon.sprite = null;
        _icon.color = Color.clear;
        _amountText.text = "";
        _unlockButton.SetActive(false);
        SetSelected(false);
    }

    public void SetSelected(bool selected)
    {
        _selectionBorder.enabled = selected;

        // Show unlock button when selected
        if (selected && AssignedItem != null)
        {
            _unlockButton.SetActive(true);
        }
        else
        {
            _unlockButton.SetActive(false);
        }
    }

    public void UpdateAmountText()
    {
        if (AssignedItem != null && AssignedItem.isStackable)
        {
            int count = _system.GetInventory().GetItemCount(AssignedItem);
            _amountText.text = count > 0 ? count.ToString() : "";

            if (count <= 0)
            {
                Clear();
            }
        }
        else
        {
            _amountText.text = "";
        }
    }

    public void OnUnlockClicked()
    {
        _system.UnlockSlot(_slotIndex);
    }

    public void OnClick()
    {
        _system.SelectActionBarSlot(_slotIndex);
    }
}