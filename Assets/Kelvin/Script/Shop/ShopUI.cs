using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class ShopUI : MonoBehaviour
{
    public enum MarketType
    {
        ClearShop,
        BlackShop
    }
    [Header("UI References")]
    [SerializeField] private GameObject _shopPanel;
    [SerializeField] private Transform _shopItemContainer;
    [SerializeField] private GameObject _shopItemPrefab;
    [SerializeField] private Text _playerGoldText;
    [SerializeField] private Button _closeButton;
    [SerializeField] private Text _shopNameText;
    [SerializeField] private TextMeshProUGUI _feedbackText;

    [Header("Settings")]
    [SerializeField] private Color _affordableColor = Color.green;
    [SerializeField] private Color _expensiveColor = Color.red;
    [SerializeField] private float _feedbackDuration = 2f;
    [SerializeField]
    private ShopSystem _currentShop;
    private List<ShopItemUI> _shopItemUIs = new List<ShopItemUI>();
    private float _feedbackTimer;
    [Header("MarketType")]
    public MarketType currentType;
    public ShopSystem ItemShop, ToolShop;
    private void Awake()
    {
        _closeButton.onClick.AddListener(Close);
        _shopPanel.SetActive(false);
    }

    private void Update()
    {
        if (_feedbackTimer > 0)
        {
            _feedbackTimer -= Time.deltaTime;
            if (_feedbackTimer <= 0)
            {
                _feedbackText.text = "";
            }
        }
    }

    public void Open(ShopSystem shopSystem, string shopName)
    {
        _currentShop = shopSystem;
        _shopNameText.text = shopName;
        _shopPanel.SetActive(true);
        UpdateShopUI();
    }

    public void Close()
    {
        _shopPanel.SetActive(false);
        _currentShop = null;
    }

    private void UpdateShopUI()
    {
        // Clear existing items
        foreach (Transform child in _shopItemContainer)
        {
            Destroy(child.gameObject);
        }
        _shopItemUIs.Clear();

        // Update player gold
        UpdatePlayerGold();

        // Create new items
        //print(_currentShop.GetAvailableItems().Count);
        foreach (var shopItem in _currentShop.GetAvailableItems())
        {
            
            var itemUI = Instantiate(_shopItemPrefab, _shopItemContainer).GetComponent<ShopItemUI>();
            itemUI.Initialize(shopItem, this);
            _shopItemUIs.Add(itemUI);
        }
    }

    public void UpdatePlayerGold()
    {
        _playerGoldText.text = $"{CurrencySystem.Instance.CurrentGold}";
    }

    public void AttemptPurchase(ShopSystem.ShopItemListing shopItem)
    {
        if (_currentShop == null) return;
        
        var result = _currentShop.BuyItem(shopItem.item);
        if (result.success)
        {
            ShowFeedback($"Purchased {shopItem.item.displayName}!", Color.green);
            UpdatePlayerGold();

            // Update all item UIs in case prices changed
            foreach (var itemUI in _shopItemUIs)
            {
                itemUI.UpdateUI();
            }
        }
        else
        {
            ShowFeedback(result.message, Color.red);
        }
    }

    private void ShowFeedback(string message, Color color)
    {
        //_feedbackText.text = message;
        //_feedbackText.color = color;
        //_feedbackTimer = _feedbackDuration;
    }

    public bool CanAfford(float price)
    {
        return CurrencySystem.Instance.CanAfford(price);
    }

    public Color GetPriceColor(float price)
    {
        return CanAfford(price) ? _affordableColor : _expensiveColor;
    }
}