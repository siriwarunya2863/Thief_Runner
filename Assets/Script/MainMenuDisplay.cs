using UnityEngine;
using TMPro;

public class MainMenuDisplay : MonoBehaviour
{
    public TMP_Text coinText;
    public TMP_Text starText;

    void Start()
    {
        if (GameManager.I != null)
        {
            int totalCoins = GameManager.I.data.totalCoins;
            int totalStars = GameManager.I.data.totalStars;

            if (coinText != null) coinText.text = totalCoins.ToString();
            if (starText != null) starText.text = totalStars.ToString();
        }
        else
        {
            Debug.LogError("GameManager ยังไม่ถูกสร้าง! ตรวจสอบว่าในฉากแรกมี GameManager อยู่หรือยัง");
        }
    }
}