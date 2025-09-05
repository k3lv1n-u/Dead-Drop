using UnityEngine;
using System.Collections.Generic;
using Invector.vItemManager;

public enum ItemType { Material, Tool, Consumable }

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
public class Item : ScriptableObject
{
    [Header("Basic Info")]
    public string itemID; // Unique identifier
    public string displayName;
    [TextArea] public string description;
    public Sprite icon;
    public GameObject worldPrefab; // For when item is dropped in world
    public ItemType itemType;

    [Header("Stacking")]
    public bool isStackable = true;
    public int maxStack = 1;

    [Header("Economics")]
    public float basePrice = 10f;
    [Range(0f, 1f)] public float sellPriceRatio = 0.7f; // Sell for 70% of base price

    [Header("Crafting")]
    public bool isCraftable = false;
    public List<CraftingRecipe> possibleRecipes;

    [Header("Usage")]
    public bool isUsable = false;
    public bool isConsumable = false;
    public GameObject equippedPrefab; // For weapons/tools

    public virtual void Use(UsableItemSystem context)
    {
        // Base implementation can be overridden by specific items
        Debug.Log($"Using {displayName}");

        if (equippedPrefab != null)
        {
            // Instantiate equipped version (e.g., weapon in hand)aa
        }
    }
    //public virtual void Use(PlayerController player)
    //{
    //    Debug.Log($"Using {displayName}");
    //}
}