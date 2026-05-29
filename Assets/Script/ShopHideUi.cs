using UnityEngine;

public class ShopHideUi : MonoBehaviour
{
    [SerializeField] private GameObject shopUI;

    void Start()
    {

        if (shopUI != null)
        {
            shopUI.SetActive(false);
        }
    }


    public void ToggleShopUI()
    {
        if (shopUI != null)
        {
            shopUI.SetActive(!shopUI.activeSelf);
        }
    }

    public void CloseShopUI()
    {
        if (shopUI != null)
        {
            shopUI.SetActive(false);
        }
    }
}
