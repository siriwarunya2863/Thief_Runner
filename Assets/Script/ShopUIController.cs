using UnityEngine;

public class ShopUIController : MonoBehaviour
{
    public GameObject shopPanel;

    // ฟังก์ชันเปิดร้าน
    public void OpenShop()
    {
        if (shopPanel != null)
        {
            shopPanel.SetActive(true);
        }
    }

    // ฟังก์ชันปิดร้าน
    public void CloseShop()
    {
        if (shopPanel != null)
        {
            shopPanel.SetActive(false);
        }
    }
}