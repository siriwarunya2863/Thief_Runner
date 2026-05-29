using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class InventoryUI : MonoBehaviour
{
    public OOPPlayer player;
    public TextMeshProUGUI energyText;

    [System.Serializable]
    public struct InventorySlot
    {
        public string itemName;
        public TextMeshProUGUI countText;
    }
    public List<InventorySlot> slots;

    void Start()
    {
        Invoke("RefreshInventoryDisplay", 0.1f);
        UpdateEnergyUI();
    }

    public void UseEnergyItem(string itemName, int healAmount)
    {
        ItemData itemToUse = Resources.Load<ItemData>("Items/" + itemName);

        if (itemToUse != null && player.inventory.GetItemCount(itemToUse) > 0)
        {
            player.inventory.UseItem(itemToUse, 1);
            player.AddEnergy(healAmount); // เรียกฟังก์ชันใหม่ใน OOPPlayer

            UpdateEnergyUI();
            RefreshInventoryDisplay();
        }
        else
        {
            Debug.LogWarning("ไม่มีไอเทมนี้ในกระเป๋า!");
        }
    }

    public void UpdateEnergyUI()
    {
        if (energyText != null) energyText.text = player.energy.ToString();
    }

    public void RefreshInventoryDisplay()
    {
        foreach (var slot in slots)
        {
            ItemData item = Resources.Load<ItemData>("Items/" + slot.itemName);
            int count = (item != null) ? player.inventory.GetItemCount(item) : 0;
            if (slot.countText != null) slot.countText.text = "x" + count;
        }
    }
}
