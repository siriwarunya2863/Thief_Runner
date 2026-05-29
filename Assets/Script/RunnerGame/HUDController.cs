using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class HUDController : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject startPanel;
    [SerializeField] private GameObject gameOverPanel;

    [Header("End Game Titles")]
    [SerializeField] private GameObject gameOverTitle; // ลาก Text Game Over มาใส่
    [SerializeField] private GameObject youWinTitle;   // ลาก Text You Win มาใส่

    [Header("UI References")]
    [SerializeField] private TMP_Text coinText;
    [SerializeField] private TMP_Text starText;
    [SerializeField] private GameObject[] hearts;

    [Header("End Game Summary Texts")]
    [SerializeField] private TMP_Text goSessionCoinText;
    [SerializeField] private TMP_Text goSessionStarText;
    [SerializeField] private TMP_Text goTotalCoinText;
    [SerializeField] private TMP_Text goTotalStarText;

    [Header("Menu UI")]
    [SerializeField] private TMP_Text menuTotalCoinText;
    [SerializeField] private TMP_Text menuTotalStarText;

    [Header("Message System")]
    [SerializeField] private TMP_Text msgText;

    void Start()
    {
        Time.timeScale = 0f;
        if (startPanel) startPanel.SetActive(true);
        if (gameOverPanel) gameOverPanel.SetActive(false);

        // อัปเดตตัวเลขหน้าเมนูทันทีถ้ามี Text
        UpdateMenuDisplay();
    }

    public void UpdateMenuDisplay()
    {
        if (menuTotalCoinText) menuTotalCoinText.text = "Total Coins: " + PlayerPrefs.GetInt("TotalCoins", 0);
        if (menuTotalStarText) menuTotalStarText.text = "Total Stars: " + PlayerPrefs.GetInt("TotalStars", 0);
    }

    public void PressStart()
    {
        if (startPanel) startPanel.SetActive(false);
        Time.timeScale = 1f;
        if (RunnerGameManager.instance) RunnerGameManager.instance.StartRunnerGame();
    }

    public void ShowDeadMenu(int sCoin, int tCoin, int sStar, int tStar)
    {
        if (gameOverPanel) gameOverPanel.SetActive(true);
        if (gameOverTitle) gameOverTitle.SetActive(true);
        if (youWinTitle) youWinTitle.SetActive(false);
        SetEndGameScores(sCoin, tCoin, sStar, tStar);
    }

    public void ShowWinMenu(int sCoin, int tCoin, int sStar, int tStar)
    {
        if (gameOverPanel) gameOverPanel.SetActive(true);
        if (gameOverTitle) gameOverTitle.SetActive(false);
        if (youWinTitle) youWinTitle.SetActive(true);
        SetEndGameScores(sCoin, tCoin, sStar, tStar);
    }

    private void SetEndGameScores(int sCoin, int tCoin, int sStar, int tStar)
    {
        if (goSessionCoinText) goSessionCoinText.text = "Coin : +" + sCoin;
        if (goTotalCoinText) goTotalCoinText.text = "TotalCoin: " + tCoin;
        if (goSessionStarText) goSessionStarText.text = "Star : +" + sStar;
        if (goTotalStarText) goTotalStarText.text = "TotalStar: " + tStar;
    }

    public void UpdateHearts(int h) { for (int i = 0; i < hearts.Length; i++) hearts[i].SetActive(i < h); }
    public void SetCoins(int c, int t) { if (coinText) coinText.text = c.ToString(); }
    public void SetStar(int c, int t) { if (starText) starText.text = c + "/" + t; }

    public void ClearMessage()
    {
        if (msgText != null)
        {
            msgText.text = "";
            msgText.gameObject.SetActive(false);
        }
    }

    public void ReloadScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}