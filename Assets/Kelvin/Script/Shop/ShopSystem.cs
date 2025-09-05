using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;

public class ShopSystem : MonoBehaviour
{
    [System.Serializable]
    public class ShopItemListing
    {
        public Item item;
        [Range(0.5f, 2f)] public float priceMultiplier = 1f;
        public int stock = -1; // -1 for infinite
        public int dailyRestockAmount = 0;

        public int currentStock;

        public float GetCurrentPrice()
        {
            if (UIManager.Instance.shopUI.currentType == ShopUI.MarketType.ClearShop)
            {
                return item.basePrice * priceMultiplier * 1.5f;
            }
            else
            {
                return item.basePrice * priceMultiplier;
            }
        }
    }

    [SerializeField] private List<ShopItemListing> _shopInventory = new List<ShopItemListing>();

    private Inventory _playerInventory;
    private CurrencySystem _playerCurrency;

    private void Awake()
    {
        DontDestroyOnLoad(this);
        //_playerInventory = _playerInventory;
        //_playerCurrency = CurrencySystem.Instance;
        InitializeStock();
    }

    private void InitializeStock()
    {
        foreach (var item in _shopInventory)
        {
            item.currentStock = item.stock;
        }
    }

    public void DailyRestock()
    {
        foreach (var item in _shopInventory)
        {
            if (item.dailyRestockAmount > 0 && item.stock != -1)
            {
                item.currentStock = Mathf.Min(
                    item.stock,
                    item.currentStock + item.dailyRestockAmount
                );
            }
        }
    }

    //public TransactionResult BuyItem(Item item)
    //{
    //    var shopItem = _shopInventory.Find(listing => listing.item == item);
    //    if (shopItem == null)
    //    {
    //        return new TransactionResult
    //        {
    //            success = false,
    //            message = "Item not available"
    //        };
    //    }

    //    // Check stock
    //    if (shopItem.currentStock == 0)
    //    {
    //        return new TransactionResult
    //        {
    //            success = false,
    //            message = "Out of stock"
    //        };
    //    }

    //    // Calculate price
    //    float price = shopItem.GetCurrentPrice();

    //    // Check player funds
    //    if (!CurrencySystem.Instance.CanAfford(price))
    //    {
    //        return new TransactionResult
    //        {
    //            success = false,
    //            message = "Not enough gold"
    //        };
    //    }

    //    // Check player inventory space
    //    //if (!_playerInventory.CanAddItem(item))
    //    //{
    //    //    return new TransactionResult
    //    //    {
    //    //        success = false,
    //    //        message = "Inventory full"
    //    //    };
    //    //}

    //    // All checks passed - execute transaction
    //    CurrencySystem.Instance.Spend(price);
    //    Inventory.Instance.AddItem(item);

    //    if (shopItem.currentStock != -1)
    //    {
    //        shopItem.currentStock--;
    //    }

    //    return new TransactionResult
    //    {
    //        success = true,
    //        message = "Purchase successful"
    //    };
    //}
    public TransactionResult  BuyItem(Item item, int amount = 1)
    {
        var shopItem = _shopInventory.Find(listing => listing.item == item);
        if (shopItem == null)
        {
            return new TransactionResult
            {
                success = false,
                message = "Item not available in shop"
            };
        }

        // Check stock
        if (shopItem.currentStock != -1 && shopItem.currentStock < amount)
        {
            return new TransactionResult
            {
                success = false,
                message = "Not enough stock available"
            };
        }

        // Calculate total price
        float totalPrice = shopItem.GetCurrentPrice() * amount;

        // Check player funds
        if (!CurrencySystem.Instance.CanAfford(totalPrice))
        {
            return new TransactionResult
            {
                success = false,
                message = "Not enough currency"
            };
        }

        // Check inventory space (considering stacking)
        if (!CanInventoryAcceptItem(item, amount))
        {
            return new TransactionResult
            {
                success = false,
                message = "Not enough inventory space"
            };
        }

        // All checks passed - execute transaction
        CurrencySystem.Instance.Spend(totalPrice);
        Inventory.Instance.AddItem(item);

        if (shopItem.currentStock != -1)
        {
            shopItem.currentStock -= amount;
        }

        return new TransactionResult
        {
            success = true,
            message = $"Purchased {amount} {item.displayName}"
        };
    }

    public List<ShopItemListing> GetAvailableItems()
    {
        return _shopInventory.FindAll(item => item.currentStock == -1 || item.currentStock > 0);
    }

    public struct TransactionResult
    {
        public bool success;
        public string message;
    }
    private bool CanInventoryAcceptItem(Item item, int amount)
    {
        if (!item.isStackable)
        {
            // Need empty slots equal to amount
            int emptySlots = Inventory.Instance.Slots.Count(s => s.Item == null);
            return emptySlots >= amount;
        }
        else
        {
            // Check existing stacks and empty slots
            int remaining = amount;
            var existingStacks = Inventory.Instance.Slots
                .Where(s => s.Item == item && s.Amount < item.maxStack)
                .ToList();

            // Fill existing stacks first
            foreach (var stack in existingStacks)
            {
                int space = item.maxStack - stack.Amount;
                int add = Mathf.Min(space, remaining);
                remaining -= add;
                if (remaining == 0) break;
            }

            // Calculate needed empty slots for remainder
            if (remaining > 0)
            {
                int neededSlots = Mathf.CeilToInt(remaining / (float)item.maxStack);
                int emptySlots = Inventory.Instance.Slots.Count(s => s.Item == null);
                return emptySlots >= neededSlots;
            }

            return true;
        }
    }
}