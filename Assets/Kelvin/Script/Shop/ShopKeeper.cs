using UnityEngine;

public class ShopKeeper : MonoBehaviour
{
    [SerializeField] private ShopSystem _shopSystem;
    [SerializeField] private string _shopName = "General Store";
    public void Awake()
    {
        DontDestroyOnLoad(this);
    }
    //private void OnMouseDown()
    //{
    //    //if (Vector3.Distance(transform.position,
    //    //    PlayerController.Instance.transform.position) < 3f)
    //    //{
    //        UIManager.Instance.shopUI.Open(_shopSystem, _shopName);
    //    //}
    //}
    public void SetClearShop()
    {
        UIManager.Instance.shopUI.currentType = ShopUI.MarketType.ClearShop;
    }
    public void DefaltShopOpen()
    {
        if (UIManager.Instance.shopUI.currentType == ShopUI.MarketType.ClearShop)
        {
            UIManager.Instance.shopUI.Open(UIManager.Instance.shopUI.ItemShop, "Clear Shop");
        }
        else
        {
            UIManager.Instance.shopUI.Open(UIManager.Instance.shopUI.ItemShop, "Black Shop");
        }
    }
    public void WeaponShopOpen()
    {
        if (UIManager.Instance.shopUI.currentType == ShopUI.MarketType.ClearShop)
        {
            UIManager.Instance.shopUI.Open(UIManager.Instance.shopUI.ToolShop, "Clear Shop");
        }
        else
        {
            UIManager.Instance.shopUI.Open(UIManager.Instance.shopUI.ToolShop, "Black Shop");
        }
    }
}