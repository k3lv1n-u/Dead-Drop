using Invector.vItemManager;
using UnityEngine;

[CreateAssetMenu(menuName = "Items/Weapon")]
public class WeaponItem : Item
{
    public float damage;
    public float range;
    public float attackRate;

    public override void Use(UsableItemSystem context)
    {
        base.Use(context);
        vItemManager.Instance.AddItem(new ItemReference(int.Parse(itemID)));
        // Implement weapon specific logic
    }
}