using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New Crafting Recipe", menuName = "Crafting/Recipe")]
public class CraftingRecipe : ScriptableObject
{
    [Header("Basic Info")]
    public string recipeName;
    [TextArea(3, 5)] public string description;
    public Sprite recipeIcon;
    public Category category;

    [Header("Requirements")]
    public List<ItemAmount> materials = new List<ItemAmount>();
    public bool requiresWorkbench = false;
    public bool requiresAnvil = false;
    public int requiredCraftingLevel = 0;

    [Header("Result")]
    public Item result;
    [Min(1)] public int resultAmount = 1;
    [Range(0, 100)] public float successChance = 100f;
    public List<ItemAmount> bonusResults = new List<ItemAmount>();

    [Header("Crafting Time")]
    [Min(0)] public float craftTime = 2f;
    public bool isInstant = false;

    [Header("Experience")]
    public int experienceReward = 10;
    public SkillType skillType = SkillType.Crafting;

    public enum Category { Tools, Weapons, Armor, Potions, Food, Miscellaneous }
    public enum SkillType { Crafting, Smithing, Cooking, Alchemy }

    #region Validation
    private void OnValidate()
    {
        // Ensure at least one material
        if (materials.Count == 0)
        {
            Debug.LogWarning($"Recipe {name} has no materials!", this);
        }

        // Validate each material
        foreach (var material in materials)
        {
            if (material.Item == null)
            {
                Debug.LogError($"Recipe {name} has null material!", this);
                continue;
            }

            if (material.Amount < 1)
            {
                Debug.LogWarning($"Recipe {name} has invalid amount for {material.Item.name}!", this);
            }
        }

        // Validate result
        if (result == null)
        {
            Debug.LogError($"Recipe {name} has no result!", this);
        }
    }
    #endregion

    #region Public API
    public string GetMaterialsString()
    {
        string materialsString = "";
        foreach (var material in materials)
        {
            materialsString += $"{material.Amount} {material.Item.displayName}, ";
        }
        return materialsString.TrimEnd(',', ' ');
    }

    public bool CanCraft(Inventory inventory)
    {
        // Check materials
        foreach (var material in materials)
        {
            if (!inventory.HasItem(material.Item, material.Amount))
            {
                return false;
            }
        }

        // Check station requirements
        //if (requiresWorkbench && !CraftingStation.IsWorkbenchAvailable())
        //    return false;

        //if (requiresAnvil && !CraftingStation.IsAnvilAvailable())
        //    return false;

        //// Check skill level
        //if (PlayerSkills.GetLevel(skillType) < requiredCraftingLevel)
        //    return false;

        return true;
    }

    public CraftResult Craft(Inventory inventory)
    {
        if (!CanCraft(inventory))
        {
            return new CraftResult
            {
                success = false,
                message = "Cannot craft this item"
            };
        }

        // Remove materials
        foreach (var material in materials)
        {
            inventory.RemoveItem(material.Item, material.Amount);
        }

        // Check success chance
        bool success = Random.Range(0f, 100f) <= successChance;

        if (success)
        {
            // Add main result
            inventory.AddItem(result, resultAmount);

            // Add bonus results
            foreach (var bonus in bonusResults)
            {
                //if (Random.Range(0f, 100f) <= bonus.Item.dropChance) // Assuming items have drop chances
                //{
                //    inventory.AddItem(bonus.Item, bonus.Amount);
                //}
            }

            // Grant experience
            //PlayerSkills.AddExperience(skillType, experienceReward);

            return new CraftResult
            {
                success = true,
                message = $"Successfully crafted {resultAmount} {result.displayName}",
                item = result
            };
        }
        else
        {
            return new CraftResult
            {
                success = false,
                message = "Crafting failed!",
                lostMaterials = true
            };
        }
    }
    #endregion

    #region Editor Helpers
#if UNITY_EDITOR
    public void AddMaterial(Item item, int amount = 1)
    {
        materials.Add(new ItemAmount(item, amount));
        UnityEditor.EditorUtility.SetDirty(this);
    }

    public void RemoveMaterial(int index)
    {
        if (index >= 0 && index < materials.Count)
        {
            materials.RemoveAt(index);
            UnityEditor.EditorUtility.SetDirty(this);
        }
    }
#endif
    #endregion
}

public struct CraftResult
{
    public bool success;
    public string message;
    public Item item;
    public bool lostMaterials;
}