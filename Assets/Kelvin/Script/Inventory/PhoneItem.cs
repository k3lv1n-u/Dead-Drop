using Invector.vItemManager;
using UnityEngine;

[CreateAssetMenu(menuName = "Items/Phone")]
public class PhoneItem : Item
{

    public override void Use(UsableItemSystem context)
    {
        base.Use(context);
        UIManager.Instance.ShowPhoneUI();
        // Implement weapon specific logic
    }
}