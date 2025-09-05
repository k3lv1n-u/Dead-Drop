using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

public class InventoryUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject _slotPrefab;
    [SerializeField] private Transform _slotParent;
    [SerializeField] private Inventory _inventory;
    
    [Header("UI Elements")]
    [SerializeField] private Text _capacityText;
    [SerializeField] private Button _closeButton;
    [SerializeField] private GameObject _shopPanel;

    private List<InventorySlotUI> _slotUIs = new List<InventorySlotUI>();
    public void Awake()
    {
        _inventory = Inventory.Instance;
        _closeButton.onClick.AddListener(Close);
        _shopPanel.SetActive(false);
        InitializeUI();
    }
    private void Start()
    {
        
        
        //_inventory.OnInventoryChanged += RefreshUI;
        gameObject.SetActive(false);
    }
    public void Update()
    {
        
    }
    private void InitializeUI()
    {
        // Clear existing
        foreach (Transform child in _slotParent)
        {
            Destroy(child.gameObject);
        }
        _slotUIs.Clear();

        // Create slots
        for (int i = 0; i < _inventory.Capacity; i++)
        {
            GameObject slotObj = Instantiate(_slotPrefab, _slotParent);
            InventorySlotUI slotUI = slotObj.GetComponent<InventorySlotUI>();
            slotUI.Initialize(_inventory.Slots[i], i);
            _slotUIs.Add(slotUI);
        }

        RefreshUI();
    }

    public void RefreshUI()
    {
        for (int i = 0; i < _inventory.Slots.Count; i++)
        {
            _slotUIs[i].UpdateUI(_inventory.Slots[i]);
        }

        // Update capacity text
        int usedSlots = _inventory.Slots.Count(slot => slot.Item != null);
        _capacityText.text = $"{usedSlots}/{_inventory.Capacity}";
    }

    public void Open()
    {
        _shopPanel.SetActive(true);
        RefreshUI();
    }

    public void Close()
    {
        gameObject.SetActive(false);
        UIManager.Instance.HideTooltip();
    }
}