using UnityEngine;

public class Hazard : MonoBehaviour
{
    [SerializeField] private int damage = 1;

    // สำหรับสิ่งกีดขวางที่เดินชนทางกล่อง RigidBody (เช่น บล็อกเหล็ก กล่องไม้)
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            // สั่งลดเลือดผ่านสมองก้อนใหม่ทันที
            if (RunnerGameManager.instance != null)
            {
                RunnerGameManager.instance.TakeDamage(damage);
            }
        }
    }

    // สำหรับสิ่งกีดขวางที่เป็นพื้นหนาม/กับดักแนวทะลุผ่าน (Trigger)
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // สั่งลดเลือดผ่านสมองก้อนใหม่ทันที
            if (RunnerGameManager.instance != null)
            {
                RunnerGameManager.instance.TakeDamage(damage);
            }
        }
    }
}