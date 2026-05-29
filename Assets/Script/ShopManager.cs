using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class ShopManager : MonoBehaviour
{
    [System.Serializable]
    public struct ShopStock
    {
        public string itemName;
        public ItemData itemData;
        public int price;
        public TextMeshProUGUI countText;
    }

    public List<ShopStock> stockList;
    public TextMeshProUGUI coinDisplay; // ลาก Text ที่โชว์เลข 644 มาใส่ช่องนี้

    void Start()
    {
        UpdateInventoryDisplay();
        RefreshCoinUI();
    }

    public void PurchaseItem(string itemName)
    {
        ShopStock selected = stockList.Find(s => s.itemName == itemName);
        if (selected.itemData == null) return;

        if (GameManager.I.data.totalCoins >= selected.price)
        {
            GameManager.I.data.totalCoins -= selected.price;

            // เพิ่มเข้า PlayerData
            int index = GameManager.I.data.itemNames.IndexOf(itemName);
            if (index != -1) GameManager.I.data.itemCounts[index]++;
            else
            {
                GameManager.I.data.itemNames.Add(itemName);
                GameManager.I.data.itemCounts.Add(1);
            }

            GameManager.I.SaveProgress();
            UpdateInventoryDisplay();
            RefreshCoinUI(); // สั่งอัปเดต UI เหรียญทันทีหลังซื้อ
            Debug.Log("ซื้อสำเร็จ!");
        }
    }

    public void UpdateInventoryDisplay()
    {
        foreach (var stock in stockList)
        {
            int index = GameManager.I.data.itemNames.IndexOf(stock.itemName);
            int count = (index != -1) ? GameManager.I.data.itemCounts[index] : 0;
            if (stock.countText != null) stock.countText.text = "x" + count;
        }
    }

    public void RefreshCoinUI()
    {
        if (coinDisplay != null)
            coinDisplay.text = GameManager.I.data.totalCoins.ToString();
    }
}