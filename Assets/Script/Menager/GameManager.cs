using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager I { get; set; }
    public PlayerData data;

    void Awake()
    {
        if (I == null)
        {
            I = this;
            data = SaveSystem.Load();
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ResetSession()
    {
        Debug.Log("Resetting session: เคลียร์ค่าด่านก่อนเริ่มเล่นใหม่");
    }

    public void SaveProgress()
    {
        SaveSystem.Save(data);
    }

    public void AddToTotalAndSave(int coins, int stars)
    {
        data.totalCoins += coins;
        data.totalStars += stars;
        SaveProgress();
    }

    public bool SpendStars(int amount)
    {
        if (data.totalStars >= amount)
        {
            data.totalStars -= amount;
            SaveProgress();
            return true;
        }
        return false;
    }

    public void UpdateLifeUI(int currentLife)
    {
        Debug.Log("อัปเดต UI ชีวิตเหลือ: " + currentLife);
    }

    public void UnlockNextLevel(int currentLevelID)
    {

        Debug.Log("Level " + currentLevelID + " completed!");
        SaveProgress();
    }
}