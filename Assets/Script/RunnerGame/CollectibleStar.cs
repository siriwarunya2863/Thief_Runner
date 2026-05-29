using UnityEngine;

public class CollectibleStar : MonoBehaviour
{
    public AudioClip mySound;
    public GameObject myEffect;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // 1. เล่นเสียงและ Effect ระเบิดประกายดาว
            if (mySound != null) AudioSource.PlayClipAtPoint(mySound, transform.position);
            if (myEffect != null) Instantiate(myEffect, transform.position, Quaternion.identity);

            // 2. 💥 ส่งข้อมูลไปที่ RunnerGameManager ตัวใหม่
            if (RunnerGameManager.instance != null)
            {
                RunnerGameManager.instance.CollectStar(1);
            }

            // 3. ลบดาวทิ้งทันทีเมื่อโดนเก็บ
            Destroy(gameObject);
        }
    }
}