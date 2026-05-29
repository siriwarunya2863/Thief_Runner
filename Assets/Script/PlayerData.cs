using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class PlayerData
{
    public int totalCoins = 0;
    public int totalStars = 0;
    public int unlockedLevel = 1;

    // เก็บชื่อไอเทมและจำนวนที่ซื้อมา
    public List<string> itemNames = new List<string>();
    public List<int> itemCounts = new List<int>();
}