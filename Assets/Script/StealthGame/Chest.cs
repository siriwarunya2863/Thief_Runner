using UnityEngine;
using Solution;

public class Chest : MonoBehaviour
{
    public int requiredKeyID;
    public GameObject YouWinPanel;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        OOPPlayer player = collision.GetComponent<OOPPlayer>();
        if (player != null && player.inventory.HasItem(requiredKeyID))
        {
            if (StealthManager.instance != null) StealthManager.instance.LevelComplete();
            if (YouWinPanel != null)
            {
                YouWinPanel.SetActive(true);
                Time.timeScale = 0;
            }
        }
    }
}