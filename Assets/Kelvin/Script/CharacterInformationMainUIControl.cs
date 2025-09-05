using UnityEngine;

public class CharacterInformationMainUIControl : MonoBehaviour
{
    public GameObject ShopUI;
    public GameObject InventoryUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ViewShopUI()
    {
        ShopUI.SetActive(true);
    }
    public void CloseShopUI()
    {
        ShopUI.SetActive(false);
    }
}
