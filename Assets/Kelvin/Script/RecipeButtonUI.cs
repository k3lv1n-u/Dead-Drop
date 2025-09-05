using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RecipeButtonUI : MonoBehaviour
{
    [SerializeField] private Image _icon;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private Image _background;
    [SerializeField] private Color _selectedColor;
    [SerializeField] private Color _normalColor;

    public CraftingRecipe Recipe { get; private set; }
    private CraftingUI _craftingUI;

    public void Initialize(CraftingRecipe recipe, CraftingUI craftingUI)
    {
        Recipe = recipe;
        _craftingUI = craftingUI;

        _icon.sprite = recipe.result.icon;
        _nameText.text = recipe.result.displayName;

        GetComponent<Button>().onClick.AddListener(OnClick);
    }

    public void SetSelected(bool selected)
    {
        _background.color = selected ? _selectedColor : _normalColor;
    }

    private void OnClick()
    {
        //_craftingUI.SelectRecipe(Recipe);
    }
}