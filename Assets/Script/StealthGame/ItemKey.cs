using UnityEngine;

[CreateAssetMenu(fileName = "KeyItem", menuName = "Items/KeyItem")]
public class ItemKey : ItemData
{
    public int ID; // เลข ID ของกุญแจนี้

    public override void Use(Identity identity)
    {
        OOPPlayer player = identity as OOPPlayer;
        if (player != null)
        {
            player.inventory.AddItem(this, 1);
            Debug.Log("เก็บกุญแจ ID: " + ID + " เข้ากระเป๋าแล้ว!");
        }
    }
}