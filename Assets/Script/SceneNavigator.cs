using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneNavigator : MonoBehaviour
{
    [Header("Panels")]
    public GameObject stealthSelectionPanel;

    public void GoToSelection() => SceneManager.LoadScene("Game");
    public void ExitGame() => Application.Quit();

    public void StartRunner()
    {
        if (GameManager.I != null)
        {
            GameManager.I.ResetSession();
            SceneManager.LoadScene("RunnerGame");
        }
    }

    public void OpenStealthSelection()
    {
        if (stealthSelectionPanel != null) stealthSelectionPanel.SetActive(true);
    }

    public void CloseStealthSelection()
    {
        if (stealthSelectionPanel != null) stealthSelectionPanel.SetActive(false);
    }

    public void StartStealth(int levelID)
    {
        int cost = (levelID == 1) ? 0 : (levelID == 2) ? 3 : 6;

        if (GameManager.I != null && GameManager.I.SpendStars(cost))
        {
            GameManager.I.ResetSession();

            PlayerPrefs.SetInt("NextLevelID", levelID);
            PlayerPrefs.Save();

            SceneManager.LoadScene("StealthGame");
        }
        else
        {
            Debug.Log("ไม่สามารถเริ่มด่านได้: ดาวไม่พอหรือไม่มี GameManager");
        }
    }

    public void BackToHome() => SceneManager.LoadScene("Home");
}