using Solution;
using UnityEngine;

public class OOPExit : Identity
{
    public GameObject YouWinPanel;
    public int requiredKeyID;

    public override void Hit(Identity hitBy)
    {
        if (hitBy is OOPPlayer player)
        {
            // เช็กสถานะกุญแจใน Inventory
            bool hasKey = player.inventory.HasItem(requiredKeyID);

            Debug.Log("หีบถูกชน! ตรวจสอบกุญแจ ID: " + requiredKeyID + " ผลลัพธ์: " + hasKey);

            if (hasKey)
            {
                // ถ้ามีกุญแจ ให้ทำภารกิจสำเร็จ
                if (StealthManager.instance != null)
                {
                    StealthManager.instance.LevelComplete();
                }

                if (YouWinPanel != null)
                {
                    YouWinPanel.SetActive(true);
                    Time.timeScale = 0; // หยุดเกมเมื่อชนะ
                }
            }
            else
            {
                // ถ้าไม่มีกุญแจ
                Debug.Log("หีบล็อก! ต้องการกุญแจ ID: " + requiredKeyID);
            }
        }
    }
}