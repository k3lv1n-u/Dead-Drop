using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class CraftingUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject _craftingPanel;
    [SerializeField] private Transform _recipeListParent;
    [SerializeField] private GameObject _recipeButtonPrefab;
    [SerializeField] private Image _resultItemIcon;
    [SerializeField] private TextMeshProUGUI _resultItemName;
    [SerializeField] private TextMeshProUGUI _resultItemDescription;
    [SerializeField] private TextMeshProUGUI _materialsText;
    [SerializeField] private Button _craftButton;
    [SerializeField] private Slider _craftProgressSlider;
    [SerializeField] private TextMeshProUGUI _craftTimeText;
    [SerializeField] private Transform _materialSlotsParent;
    [SerializeField] private GameObject _materialSlotPrefab;

    [Header("Colors")]
    [SerializeField] private Color _canCraftColor = Color.green;
    [SerializeField] private Color _cannotCraftColor = Color.red;
    [SerializeField] private Color _hasMaterialColor = Color.white;
    [SerializeField] private Color _missingMaterialColor = new Color(1, 0.5f, 0.5f, 1);

    private CraftingSystem _craftingSystem;
    private Inventory _playerInventory;
    private List<RecipeButtonUI> _recipeButtons = new List<RecipeButtonUI>();
    private CraftingRecipe _selectedRecipe;
    private bool _isCrafting;
    private float _craftTimer;

    //private void Awake()
    //{
    //    _craftingSystem = CraftingSystem.Instance;
    //    _playerInventory = InventoryManager.Instance.playerInventory;
    //    _craftingPanel.SetActive(false);
    //    _craftProgressSlider.gameObject.SetActive(false);
    //}

    //private void OnEnable()
    //{
    //    _craftingSystem.OnRecipesUpdated += UpdateRecipes;
    //    _playerInventory.OnInventoryChanged += UpdateMaterials;
    //}

    //private void OnDisable()
    //{
    //    _craftingSystem.OnRecipesUpdated -= UpdateRecipes;
    //    _playerInventory.OnInventoryChanged -= UpdateMaterials;
    //}

    //private void Update()
    //{
    //    if (_isCrafting)
    //    {
    //        _craftTimer -= Time.deltaTime;
    //        _craftProgressSlider.value = 1 - (_craftTimer / _selectedRecipe.craftTime);

    //        if (_craftTimer <= 0)
    //        {
    //            CompleteCrafting();
    //        }
    //    }
    //}

    //public void Open()
    //{
    //    _craftingPanel.SetActive(true);
    //    UpdateRecipes();
    //    SelectRecipe(_craftingSystem.GetAvailableRecipes().Count > 0 ?
    //        _craftingSystem.GetAvailableRecipes()[0] : null);
    //}

    //public void Close()
    //{
    //    _craftingPanel.SetActive(false);
    //    _isCrafting = false;
    //    _craftProgressSlider.gameObject.SetActive(false);
    //}

    //private void UpdateRecipes()
    //{
    //    // Clear existing buttons
    //    foreach (Transform child in _recipeListParent)
    //    {
    //        Destroy(child.gameObject);
    //    }
    //    _recipeButtons.Clear();

    //    // Create new buttons for each recipe
    //    foreach (var recipe in _craftingSystem.GetAvailableRecipes())
    //    {
    //        var buttonObj = Instantiate(_recipeButtonPrefab, _recipeListParent);
    //        var recipeButton = buttonObj.GetComponent<RecipeButtonUI>();
    //        recipeButton.Initialize(recipe, this);
    //        _recipeButtons.Add(recipeButton);
    //    }

    //    // Select first recipe if none selected
    //    if (_selectedRecipe == null && _craftingSystem.GetAvailableRecipes().Count > 0)
    //    {
    //        SelectRecipe(_craftingSystem.GetAvailableRecipes()[0]);
    //    }
    //}

    //public void SelectRecipe(CraftingRecipe recipe)
    //{
    //    _selectedRecipe = recipe;
    //    UpdateRecipeDetails();

    //    // Highlight selected button
    //    foreach (var button in _recipeButtons)
    //    {
    //        button.SetSelected(button.Recipe == recipe);
    //    }
    //}

    //private void UpdateRecipeDetails()
    //{
    //    if (_selectedRecipe == null)
    //    {
    //        _resultItemIcon.gameObject.SetActive(false);
    //        _resultItemName.text = "No Recipe Selected";
    //        _resultItemDescription.text = "";
    //        _materialsText.text = "";
    //        _craftButton.interactable = false;
    //        return;
    //    }

    //    // Result item info
    //    _resultItemIcon.gameObject.SetActive(true);
    //    _resultItemIcon.sprite = _selectedRecipe.result.icon;
    //    _resultItemName.text = _selectedRecipe.result.displayName;
    //    _resultItemDescription.text = _selectedRecipe.result.description;

    //    // Materials required
    //    string materialsString = "";
    //    foreach (var material in _selectedRecipe.materials)
    //    {
    //        bool hasEnough = _playerInventory.HasItem(material.item, material.amount);
    //        string colorTag = hasEnough ? "<color=white>" : "<color=#FF8888>";
    //        materialsString += $"{colorTag}{material.amount} {material.item.displayName}</color>\n";
    //    }
    //    _materialsText.text = materialsString;

    //    // Update material slots
    //    foreach (Transform child in _materialSlotsParent)
    //    {
    //        Destroy(child.gameObject);
    //    }

    //    foreach (var material in _selectedRecipe.materials)
    //    {
    //        var slotObj = Instantiate(_materialSlotPrefab, _materialSlotsParent);
    //        var slotUI = slotObj.GetComponent<MaterialSlotUI>();
    //        slotUI.Initialize(material.item, material.amount,
    //            _playerInventory.HasItem(material.item, material.amount));
    //    }

    //    // Craft button state
    //    bool canCraft = _craftingSystem.CanCraft(_selectedRecipe);
    //    _craftButton.interactable = canCraft;
    //    _craftButton.image.color = canCraft ? _canCraftColor : _cannotCraftColor;

    //    // Craft time
    //    _craftTimeText.text = $"Time: {_selectedRecipe.craftTime}s";
    //}

    //private void UpdateMaterials()
    //{
    //    if (_selectedRecipe != null)
    //    {
    //        UpdateRecipeDetails();
    //    }
    //}

    //public void OnCraftButtonClicked()
    //{
    //    if (_selectedRecipe == null || _isCrafting) return;

    //    if (_craftingSystem.CanCraft(_selectedRecipe))
    //    {
    //        StartCrafting();
    //    }
    //}

    //private void StartCrafting()
    //{
    //    _isCrafting = true;
    //    _craftTimer = _selectedRecipe.craftTime;
    //    _craftProgressSlider.gameObject.SetActive(true);
    //    _craftProgressSlider.value = 0;
    //    _craftButton.interactable = false;

    //    // Lock inventory during crafting
    //    InventoryManager.Instance.SetInventoryLock(true);
    //}

    //private void CompleteCrafting()
    //{
    //    _isCrafting = false;
    //    _craftProgressSlider.gameObject.SetActive(false);

    //    var result = _craftingSystem.Craft(_selectedRecipe);

    //    if (result.success)
    //    {
    //        // Success feedback
    //        Debug.Log(result.message);
    //        UIManager.Instance.ShowFloatingText("Crafting Complete!", Color.green);
    //    }
    //    else
    //    {
    //        // Error feedback
    //        Debug.LogError(result.message);
    //        UIManager.Instance.ShowFloatingText("Crafting Failed!", Color.red);
    //    }

    //    // Unlock inventory
    //    InventoryManager.Instance.SetInventoryLock(false);

    //    // Update UI
    //    UpdateRecipes();
    //}
}