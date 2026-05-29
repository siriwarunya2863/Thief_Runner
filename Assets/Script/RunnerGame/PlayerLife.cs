using UnityEngine;
using System.Collections;

public class PlayerLife : MonoBehaviour
{
    [Header("HP Settings")]
    [SerializeField] private int maxHP = 3; // ปรับเป็น 3 ตามแผนโจร 3 หัวใจ
    [SerializeField] private int currentHP;

    [Header("Visual Feedback")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color hitColor = Color.red; // เก็บตัวแดงไว้ตามต้องการ
    [SerializeField] private float flashDuration = 0.15f;
    [SerializeField] private bool blinkWhileInvincible = true;

    [Header("Invincibility")]
    [SerializeField] private float invincibleTime = 1.0f;

    [SerializeField] private MonoBehaviour playerController;
    [SerializeField] private Rigidbody2D rb;

    bool _invincible;
    Coroutine _coFlash;

    void Start()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (rb == null) rb = GetComponent<Rigidbody2D>();

        ResetHP();
    }

    public void ResetHP()
    {
        currentHP = maxHP;
        UpdateUI(); // แจ้ง UI ให้โชว์หัวใจเต็ม
    }

    // แก้ไขพารามิเตอร์ให้เป็น Vector2 ปกติของ Unity
    public void TakeDamage(int amount)
    {
        if (_invincible || currentHP <= 0) return;

        currentHP -= amount;
        UpdateUI(); // อัปเดตหัวใจบนจอ

        StartCoroutine(CoFlash()); // เรียกใช้ตัวแดงที่เก็บไว้

        if (currentHP <= 0)
        {
            Kill();
        }
        else
        {
            StartCoroutine(CoInvincible(invincibleTime));
        }
    }

    IEnumerator CoFlash()
    {
        if (spriteRenderer == null) yield break;

        Color original = Color.white;
        spriteRenderer.color = hitColor; // เปลี่ยนเป็นสีแดง
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.color = original;
    }

    IEnumerator CoInvincible(float seconds)
    {
        _invincible = true;

        float elapsed = 0;
        while (elapsed < seconds)
        {
            if (blinkWhileInvincible)
            {
                // ทำตัวกะพริบใสๆ แทนตัวแดง (เพราะตัวแดงใช้ตอนโดนชนไปแล้ว)
                spriteRenderer.color = new Color(1, 1, 1, 0.2f);
                yield return new WaitForSeconds(0.1f);
                spriteRenderer.color = Color.white;
                yield return new WaitForSeconds(0.1f);
                elapsed += 0.2f;
            }
            else
            {
                yield return null;
                elapsed += Time.deltaTime;
            }
        }

        _invincible = false;
        spriteRenderer.color = Color.white;
    }

    public void Kill()
    {
        RunnerGameManager.instance.PlayerDied();
    }

    private void UpdateUI()
    {
        // ส่งค่าไปให้ GameManager ช่วยอัปเดตหัวใจบนจอ
        GameManager.I?.UpdateLifeUI(currentHP);
    }

    public void StopMotion() { if (rb != null) rb.linearVelocity = Vector2.zero; }
    public void TeleportTo(Vector3 pos) { transform.position = pos; }
    public void SetControlEnabled(bool enabled) { if (playerController != null) playerController.enabled = enabled; }

    // เพิ่มฟังก์ชันนี้ลงไปในคลาส PlayerLife
    public void SetInvincible(float seconds)
    {
        if (_coInv != null) StopCoroutine(_coInv);

        _coInv = StartCoroutine(CoInvincible(seconds));
    }

    // และตรวจสอบว่ามีตัวแปรนี้ประกาศไว้ด้านบนด้วยนะครับ
    private Coroutine _coInv;
}