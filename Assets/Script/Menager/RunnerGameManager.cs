using UnityEngine;

public class RunnerGameManager : MonoBehaviour
{
    public static RunnerGameManager instance;

    [Header("Session Stats")]
    public int localCoins = 0;
    public int localStars = 0;
    public int currentHealth = 3;
    public int maxHealth = 3;

    [Header("UI & State")]
    [SerializeField] private HUDController hud;
    [SerializeField] private GameObject startPanel;

    private bool isGameStarted = false;
    private bool isGameOver = false;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        Time.timeScale = 0f;
        localCoins = 0;
        localStars = 0;
        currentHealth = maxHealth;
    }

    public void StartRunnerGame()
    {
        isGameStarted = true;
        Time.timeScale = 1f; 
        if (startPanel != null) startPanel.SetActive(false);
    }

    // --- ระบบ Gameplay ---
    public void TakeDamage(int dmg = 1)
    {
        if (isGameOver || !isGameStarted) return;
        currentHealth -= dmg;
        hud?.UpdateHearts(currentHealth);
        if (currentHealth <= 0) PlayerDied();
    }

    public void CollectCoin(int amt)
    {
        if (isGameOver) return;
        localCoins += amt;
        hud?.SetCoins(localCoins, 0);
    }

    public void CollectStar(int amt = 1)
    {
        if (isGameOver) return;
        localStars += amt;
        hud?.SetStar(localStars, 3);
    }

    // --- ระบบจบเกมและบันทึกข้อมูล ---
    private void FinalizeSession()
    {
        if (GameManager.I != null)
        {
            GameManager.I.AddToTotalAndSave(localCoins, localStars);
        }
    }

    public void PlayerDied()
    {
        if (isGameOver) return;
        isGameOver = true;
        Time.timeScale = 0f;

        FinalizeSession();

        // ดึงค่าล่าสุดจาก GameManager มาโชว์ที่เมนู
        int totalCoins = (GameManager.I != null) ? GameManager.I.data.totalCoins : 0;
        int totalStars = (GameManager.I != null) ? GameManager.I.data.totalStars : 0;
        hud?.ShowDeadMenu(localCoins, totalCoins, localStars, totalStars);
    }

    public void LevelComplete()
    {
        if (isGameOver) return;
        isGameOver = true;
        Time.timeScale = 0f;

        FinalizeSession();

        int totalCoins = (GameManager.I != null) ? GameManager.I.data.totalCoins : 0;
        int totalStars = (GameManager.I != null) ? GameManager.I.data.totalStars : 0;
        hud?.ShowWinMenu(localCoins, totalCoins, localStars, totalStars);
    }
}