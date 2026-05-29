using NUnit.Framework.Interfaces;
using Solution;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    // ใช้ Dictionary เพื่อเก็บข้อมูล ItemData คู่กับ จำนวน (int)
    public Dictionary<ItemData, int> items = new Dictionary<ItemData, int>();

    // 1. เพิ่มไอเท็ม (ใช้ ItemData)
    public void AddItem(ItemData item, int amount)
    {
        if (items.ContainsKey(item))
        {
            items[item] += amount;
        }
        else
        {
            items.Add(item, amount);
        }
        Debug.Log($"Added {amount} of {item.name}. Total: {items[item]}");
    }

    // 2. เพิ่มไอเท็ม (ใช้ชื่อ - สำหรับโหลดจากเซฟ)
    public void AddItemByName(string itemName, int amount)
    {
        // ค้นหา ItemData จากชื่อในโฟลเดอร์ Resources/Items/
        ItemData item = Resources.Load<ItemData>("Items/" + itemName);
        if (item != null)
        {
            AddItem(item, amount);
        }
        else
        {
            Debug.LogError("ไม่พบไฟล์ ItemData ชื่อ: " + itemName + " ใน Resources/Items/");
        }
    }

    // 3. ลบไอเท็ม (ใช้งาน)
    public void UseItem(ItemData item, int amount)
    {
        if (HasItem(item, amount))
        {
            items[item] -= amount;
            Debug.Log($"Used {amount} of {item.name}. Remaining: {items[item]}");

            if (items[item] <= 0)
            {
                items.Remove(item);
            }
        }
        else
        {
            Debug.LogWarning($"Not enough {item.name} to use!");
        }
    }

    // 4. ตรวจสอบว่ามีไอเท็มเพียงพอหรือไม่
    public bool HasItem(ItemData item, int amount)
    {
        return items.ContainsKey(item) && items[item] >= amount;
    }

    // 5. ตรวจสอบกุญแจด้วย ID (สำหรับหีบและประตู)
    public bool HasItem(int itemID)
    {
        foreach (var pair in items)
        {
            if (pair.Key is ItemKey keyItem && keyItem.ID == itemID)
            {
                return true;
            }
        }
        return false;
    }

    // 6. ตรวจสอบจำนวนไอเท็มที่มีอยู่
    public int GetItemCount(ItemData item)
    {
        if (items.ContainsKey(item))
        {
            return items[item];
        }
        return 0;
    }

    // 7. แสดงรายการทั้งหมดในคลัง (สำหรับ Debug)
    public void PrintInventory()
    {
        Debug.Log("--- Current Inventory ---");
        foreach (var pair in items)
        {
            Debug.Log($"Item: {pair.Key.name} | Amount: {pair.Value}");
        }
        if (items.Count == 0) Debug.Log("Inventory is empty.");
    }
}