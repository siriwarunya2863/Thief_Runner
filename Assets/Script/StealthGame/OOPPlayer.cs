using UnityEngine;

public class OOPPlayer : Character
{
    public Inventory inventory;
    public bool isAutoMoveing;
    public GridController gridController;

    // --- กุญแจและพลังงานใช้ผ่าน inventory ทั้งหมด ---

    public void Awake() { enabled = true; }
    public void OnEnable() { enabled = true; }

    public void InitializePlayer(LevelData data)
    {
        base.energy = data.maxEnergy;
        base.maxEnergy = data.maxEnergy;
        UpdateSpriteColorBasedOnHealth();
    }

    public void Update()
    {
        if (!enabled) enabled = true;
        if (!isAutoMoveing)
        {
            if (Input.GetKeyDown(KeyCode.W)) Move(Vector2.up);
            if (Input.GetKeyDown(KeyCode.S)) Move(Vector2.down);
            if (Input.GetKeyDown(KeyCode.A)) Move(Vector2.left);
            if (Input.GetKeyDown(KeyCode.D)) Move(Vector2.right);
        }
    }

    // ฟังก์ชันเพิ่มพลังงาน (เรียกจาก UI หรือ Item)
    public void AddEnergy(int amount)
    {
        base.energy += amount;
        if (base.energy > base.maxEnergy) base.energy = base.maxEnergy;
        UpdateSpriteColorBasedOnHealth();
    }

    // ฟังก์ชันสำหรับเก็บกุญแจเข้า Inventory
    public void PickUpKey(ItemData keyItem)
    {
        inventory.AddItem(keyItem, 1);
        Debug.Log($"[OOPPlayer] เก็บกุญแจ {keyItem.name} เข้า Inventory แล้ว");
    }

    // ฟังก์ชันเช็คกุญแจ (หีบจะเรียกตัวนี้ และมันจะไปเช็คใน Inventory ให้)
    public bool HasKey(int keyID)
    {
        return inventory != null && inventory.HasItem(keyID);
    }

    public override void Move(Vector2 direction)
    {
        if (base.energy <= 0 || isAutoMoveing) return;

        int toX = (int)(transform.position.x + direction.x);
        int toY = (int)(transform.position.y + direction.y);
        int rows = mapGenerator.mapdata.GetLength(0);
        int cols = mapGenerator.mapdata.GetLength(1);

        if (toX >= 0 && toX < rows && toY >= 0 && toY < cols)
        {
            Identity target = mapGenerator.GetMapData(toX, toY);
            if (target != null && target.CompareTag("Wall"))
            {
                base.energy--; UpdateSpriteColorBasedOnHealth(); CheckDead(); return;
            }
            if (target != null) target.Hit(this);

            UpdatePosition(toX, toY);
            if (gridController != null) gridController.ToggleAllLasers();
            CheckLaserCollision();
            base.energy--;
            CheckDead();
        }
    }

    private void CheckLaserCollision()
    {
        Identity currentSpot = mapGenerator.GetMapData((int)transform.position.x, (int)transform.position.y);
        if (currentSpot != null && currentSpot.CompareTag("Laser"))
        {
            Laser laser = currentSpot.GetComponent<Laser>();
            if (laser != null && laser.isActive) ForceDie();
        }
    }

    protected override void CheckDead()
    {
        base.CheckDead();
        if (base.energy <= 0)
        {
            isAutoMoveing = true;
            if (Solution.StealthManager.instance != null) Solution.StealthManager.instance.HandlePlayerCaught();
            Destroy(gameObject);
        }
    }

    public void ForceDie() { base.energy = 0; CheckDead(); }
    public void MoveUp() => Move(Vector2.up);
    public void MoveDown() => Move(Vector2.down);
    public void MoveLeft() => Move(Vector2.left);
    public void MoveRight() => Move(Vector2.right);
}