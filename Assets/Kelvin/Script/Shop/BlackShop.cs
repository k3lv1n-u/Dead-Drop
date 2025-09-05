using UnityEngine;

public class BlackShop : MonoBehaviour
{
    [SerializeField] private ShopSystem _shopSystem;
    [SerializeField] private string _shopName = "General Store";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            UIManager.Instance.shopUI.currentType = ShopUI.MarketType.BlackShop;
            UIManager.Instance.shopUI.Open(UIManager.Instance.shopUI.ItemShop, "Black Shop");
        }
    }
}
