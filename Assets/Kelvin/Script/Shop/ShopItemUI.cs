using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopItemUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image _itemIcon;
    [SerializeField] private Text _itemNameText;
    [SerializeField] private Text _priceText;
    [SerializeField] private Text _stockText;
    [SerializeField] private Button _buyButton;
    [SerializeField] private Image _buyButtonImage;

    [SerializeField]private ShopSystem.ShopItemListing _shopItem;
    private ShopUI _shopUI;

    public void Initialize(ShopSystem.ShopItemListing shopItem, ShopUI shopUI)
    {
        _shopItem = shopItem;
        _shopUI = shopUI;

        _itemIcon.sprite = shopItem.item.icon;
        _itemNameText.text = shopItem.item.displayName;

        _buyButton.onClick.AddListener(OnBuyClicked);

        UpdateUI();
    }

    public void UpdateUI()
    {
        
        float price = _shopItem.GetCurrentPrice();
        _priceText.text = price.ToString();
        _priceText.color = _shopUI.GetPriceColor(price);

        _buyButton.interactable = _shopUI.CanAfford(price);
        //_buyButtonImage.color = _shopUI.CanAfford(price) ?
        //    _shopUI.GetPriceColor(price) : Color.gray;

        // Update stock display
        if (_shopItem.currentStock == -1)
        {
            //_stockText.text = "∞";
        }
        else
        {
            //_stockText.text = _shopItem.currentStock.ToString();
            _buyButton.interactable &= _shopItem.currentStock > 0;
        }
    }

    public void OnBuyClicked()
    {
        _shopUI.AttemptPurchase(_shopItem);
    }
}