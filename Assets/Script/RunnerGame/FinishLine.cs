using UnityEngine;

public class FinishLine : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // เช็คว่าตัวละครผู้เล่นวิ่งมาชนเส้นชัยใช่ไหม
        if (other.CompareTag("Player"))
        {
            // 💥 เปลี่ยนจากการเรียก GameManager ตัวใหญ่ มาเรียกใช้ RunnerGameManager ตัวใหม่แทน
            if (RunnerGameManager.instance != null)
            {
                RunnerGameManager.instance.LevelComplete();
            }
            else
            {
                Debug.LogError("ไม่พบ RunnerGameManager ในฉากวิ่ง! อย่าลืมสร้างวัตถุและแปะสคริปต์ไว้ใน Scene ด้วยครับ");
            }
        }
    }
}