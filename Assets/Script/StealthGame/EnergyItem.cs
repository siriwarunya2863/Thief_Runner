using UnityEngine;

[CreateAssetMenu(fileName = "NewEnergyItem", menuName = "Items/EnergyItem")]
public class EnergyItem : ItemData
{
    public int energyAmount;

    public override void Use(Identity identity)
    {
        OOPPlayer player = identity as OOPPlayer;
        if (player != null)
        {
            player.AddEnergy(energyAmount);
            Debug.Log($"ใช้ {ItemName} เพิ่มพลังงาน {energyAmount} หน่วย");
        }
    }
}