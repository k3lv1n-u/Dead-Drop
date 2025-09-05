using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("UI Panels")]
    public InventoryUI inventoryUI;
    public CraftingUI craftingUI;
    public ShopUI shopUI;
    public GameObject ChatUI;
    public GameObject totalUI;
    public GameObject gameUI;
    public GameObject PhoneUI;
    public GameObject MapUI;
    //public TooltipUI tooltipUI;
    //public ContextMenuUI contextMenuUI;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void ToggleInventory()
    {
        if (inventoryUI.gameObject.activeSelf)
        {
            inventoryUI.Close();
        }
        else
        {
            inventoryUI.Open();
            //craftingUI.Close();
            //shopUI.Close();
        }
    }

    public void OpenCrafting()
    {
        //craftingUI.Open();
        inventoryUI.Open();
        //shopUI.Close();
    }

    public void OpenShop(ShopSystem shopSystem)
    {
        //shopUI.SetShop(shopSystem);
        //shopUI.Open();
        inventoryUI.Open();
        //craftingUI.Close();
    }

    public void ShowTooltip(Vector2 position, string content)
    {
        //tooltipUI.Show(position, content);
    }

    public void HideTooltip()
    {
        //tooltipUI.Hide();
    }

    public void ShowContextMenu(Vector2 position, Item item)
    {
        //contextMenuUI.Show(position, item);
    }
    public void Finished()
    {
        print("IT IS THE FINISHED");
    }
    public void ShowChatUI()
    {
        ChatUI.SetActive(true);
    }
    public void HideChatUI()
    {
        ChatUI.SetActive(false);
    }
    public void HideTotalUI()
    {
        totalUI.SetActive(false);
    }
    public void ShowTotalUI()
    {
        totalUI.SetActive(true);
    }
    public void ShowGameUI()
    {
        gameUI.SetActive(true);
    }
    public void HideGameUI()
    {
        gameUI.SetActive(false);
    }
    public void ShowPhoneUI()
    {
        PhoneUI.SetActive(true);
    }
    public void HidePhoneUI()
    {
        PhoneUI.SetActive(false);
    }
    public void ShowMapUI()
    {
        //ShowPhoneUI();
        MapUI.SetActive(true);
    }
    public void HideMapUI()
    {
        //HidePhoneUI();
        MapUI.SetActive(false);
    }
}