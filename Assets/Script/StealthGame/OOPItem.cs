using NUnit.Framework.Interfaces;
using Solution;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

public class OOPItem : Identity
{
    SpriteRenderer spriteRenderer;
    public ItemData itemData;

    public override void SetUP()
    {
        base.SetUP();
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = itemData.icon;
    }

    public override void Hit(Identity hitBy)
    {
        OOPPlayer player = hitBy as OOPPlayer;
        if (player != null)
        {
            // ถ้าเป็นกุญแจ ให้เก็บลง List ID เฉพาะ
            if (itemData is ItemKey keyItem)
            {
                player.PickUpKey(keyItem);
            }
            else
            {
                // ถ้าเป็นของใช้ ให้เข้า Inventory ปกติ
                itemData.Use(hitBy);
            }

            // แจ้งเตือน
            if (Solution.StealthManager.instance != null)
            {
                Solution.StealthManager.instance.ShowNotification("Got Item/Key!", 2f);
            }
        }

        Destroy(this.gameObject);
    }
}