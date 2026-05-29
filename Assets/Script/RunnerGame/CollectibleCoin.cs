using UnityEngine;

public class CollectibleCoin : MonoBehaviour
{
    public AudioClip mySound;
    public GameObject myEffect;

    [SerializeField] private int value = 1;

    void Reset()
    {
        var c = GetComponent<Collider2D>();
        if (c != null) c.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // ตรวจสอบว่าวัตถุที่มาชนมี Tag เป็น Player หรือไม่
        if (other.CompareTag("Player"))
        {
            // 1. เล่นเสียงเก็บเหรียญ
            if (mySound != null)
            {
                AudioSource.PlayClipAtPoint(mySound, transform.position);
            }

            // 2. แสดงเอฟเฟกต์ภาพระเบิด/ประกาย
            if (myEffect != null)
            {
                Instantiate(myEffect, transform.position, Quaternion.identity);
            }

            // 3. ส่งจำนวนเหรียญไปให้ RunnerGameManager เป็นคนนับแต้มรอบนี้
            if (RunnerGameManager.instance != null)
            {
                RunnerGameManager.instance.CollectCoin(value);
            }

            // 4. ทำลายวัตถุเหรียญทิ้งทันที
            Destroy(gameObject);
        }
    }
}
