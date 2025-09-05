using UnityEngine;
using System.Collections.Generic;

public class CraftingSystem : MonoBehaviour
{
    public static CraftingSystem Instance { get; private set; }
    
    [SerializeField] private List<CraftingRecipe> _knownRecipes = new List<CraftingRecipe>();
    
    public event System.Action OnRecipesUpdated;
    
    private Inventory _inventory;
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        //_inventory = InventoryManager.Instance.playerInventory;
    }
    
    public void LearnRecipe(CraftingRecipe recipe)
    {
        if (!_knownRecipes.Contains(recipe))
        {
            _knownRecipes.Add(recipe);
            OnRecipesUpdated?.Invoke();
        }
    }

    public bool CanCraft(CraftingRecipe recipe)
    {
        //return _inventory.HasItem(recipe.materials);
        return true;

    }

    public CraftResult Craft(CraftingRecipe recipe)
    {
        if (!CanCraft(recipe))
        {
            return new CraftResult { 
                success = false, 
                message = "Not enough materials" 
            };
        }
        
        // Remove materials
        foreach (var material in recipe.materials)
        {
            //_inventory.RemoveItem(material.item, material.amount);
        }
        
        // Add result
        bool added = _inventory.AddItem(recipe.result, recipe.resultAmount);
        
        if (!added)
        {
            // Try to return materials if failed to add result
            foreach (var material in recipe.materials)
            {
                //_inventory.AddItem(material.item, material.amount);
            }
            return new CraftResult { 
                success = false, 
                message = "Not enough inventory space" 
            };
        }
        
        return new CraftResult { 
            success = true, 
            message = $"Crafted {recipe.result.displayName}" 
        };
    }
    
    public List<CraftingRecipe> GetAvailableRecipes()
    {
        return _knownRecipes.FindAll(recipe => CanCraft(recipe));
    }
    
    public List<CraftingRecipe> GetAllRecipes()
    {
        return new List<CraftingRecipe>(_knownRecipes);
    }
}