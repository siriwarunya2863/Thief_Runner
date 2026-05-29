using Solution;
using UnityEngine;

public class OOPEnemy : MonoBehaviour
{
    // เปลี่ยนมาเน้นการตรวจจับการปะทะเพียงอย่างเดียว
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // ตรวจสอบว่าสิ่งที่เดินมาชนคือ Player หรือไม่
        if (collision.CompareTag("Player"))
        {
            Debug.Log("โดนตำรวจจับแล้ว! จบเกม");

            // เรียกฟังก์ชัน GameOver จาก StealthManager
            if (StealthManager.instance != null)
            {
                StealthManager.instance.GameOver();
            }
        }
    }
}