using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

namespace Solution
{
    public class StealthManager : MonoBehaviour
    {
        public static StealthManager instance;

        public int starsToGive = 1;

        public GameObject gameOverPanel;
        public GameObject winPanel;

        public OOPPlayer player;

        public TMP_Text energyText;
        public TMP_Text notificationText;

        private bool isGameEnded = false;

        void Awake()
        {
            instance = this;

            GameObject[] oldLasers = GameObject.FindGameObjectsWithTag("Laser");

            foreach (GameObject l in oldLasers)
            {
                DestroyImmediate(l);
            }

            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);

            if (winPanel != null)
                winPanel.SetActive(false);

            if (notificationText != null)
                notificationText.gameObject.SetActive(false);

            Time.timeScale = 1;
            isGameEnded = false;
        }

        void Update()
        {
            OOPPlayer activePlayer = Object.FindObjectOfType<OOPPlayer>();

            if (activePlayer != null)
            {
                player = activePlayer;
                energyText.text = "Energy: " + player.energy.ToString();
            }
            else
            {
                energyText.text = "Energy: 0";
            }
        }

        public void ShowNotification(string message, float duration)
        {
            StartCoroutine(NotificationRoutine(message, duration));
        }

        private System.Collections.IEnumerator NotificationRoutine(string message, float duration)
        {
            if (notificationText != null)
            {
                notificationText.text = message;
                notificationText.gameObject.SetActive(true);

                yield return new WaitForSeconds(duration);

                notificationText.gameObject.SetActive(false);
            }
        }

        public void HandlePlayerCaught()
        {
            if (isGameEnded)
                return;

            isGameEnded = true;

            if (player != null)
                player.energy = 0;

            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
                Time.timeScale = 0;
            }
        }

        public void RestartGame()
        {
            GameObject[] oldLasers = GameObject.FindGameObjectsWithTag("Laser");

            foreach (GameObject l in oldLasers)
            {
                DestroyImmediate(l);
            }

            isGameEnded = false;

            Time.timeScale = 1;

            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void GameOver()
        {
            RestartGame();
        }

        public void LevelComplete()
        {
            isGameEnded = true;

            if (GameManager.I != null)
            {
                GameManager.I.SaveProgress();
            }

            if (winPanel != null)
            {
                winPanel.SetActive(true);
                Time.timeScale = 0;
            }
        }
    }
}