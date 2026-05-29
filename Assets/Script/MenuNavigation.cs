using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuNavigation : MonoBehaviour
{
    // สำหรับหน้า Home
    public void StartGame() => SceneManager.LoadScene("LevelSelection");
    public void ExitGame()
    {
        Debug.Log("Exiting Game...");
        Application.Quit();
    }

    // สำหรับหน้า Selection
    public void GoToRunner()
    {
        // ก่อนเข้าเกมวิ่ง ควร Reset ข้อมูลด่านเก่าก่อน
        GameManager.I?.ResetSession();
        SceneManager.LoadScene("RunnerGame");
    }
    public void GoToStealth(int level)
    {
        // ตัวอย่าง: ถ้าจะเล่นด่าน Stealth ต้องใช้ 5 ดาว
        int cost = 5;

        if (GameManager.I != null && GameManager.I.SpendStars(cost))
        {
            // ถ้าจ่ายดาวสำเร็จ (มีดาวพอ) ให้เข้าเกม
            GameManager.I.ResetSession();
            SceneManager.LoadScene("StealthLevel" + level);
        }
        else
        {
            // ถ้าดาวไม่พอ อาจจะเด้งข้อความบอกผู้เล่น (หรือ Debug ไว้ก่อน)
            Debug.Log("Not enough stars to unlock this level!");
        }
    }
    public void GoToHome() => SceneManager.LoadScene("Home");
}