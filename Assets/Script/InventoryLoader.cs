using UnityEngine;

public class InventoryLoader : MonoBehaviour
{
    public OOPPlayer player;

    void Start()
    {
        if (GameManager.I == null)
        {
            Debug.LogError("GameManager.I ยังไม่ถูกสร้าง! หรือหาไม่เจอ");
            return;
        }

        if (player != null && player.inventory != null)
        {
            if (GameManager.I.data != null && GameManager.I.data.itemNames != null)
            {
                for (int i = 0; i < GameManager.I.data.itemNames.Count; i++)
                {
                    string name = GameManager.I.data.itemNames[i];
                    int count = GameManager.I.data.itemCounts[i];

                    player.inventory.AddItemByName(name, count);
                }
                Debug.Log("โหลดของเข้ากระเป๋าเรียบร้อย!");

                // เรียกให้ UI อัปเดตทันทีที่โหลดเสร็จ
                InventoryUI ui = Object.FindObjectOfType<InventoryUI>();
                if (ui != null)
                {
                    ui.RefreshInventoryDisplay();
                }
            }
        }
        else
        {
            Debug.LogError("Player หรือ Inventory ยังไม่ได้ลากมาใส่ใน Inspector!");
        }
    }
}