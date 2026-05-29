using UnityEngine;

public class Character : Identity
{
    public int energy;
    public int maxEnergy;
    public int AttackPoint;

    protected bool isAlive;
    protected bool isFreeze;

    public SpriteRenderer spriteRenderer;

    public Color normalColor = Color.white;
    public Color damagedColor1 = Color.yellow;
    public Color damagedColor2 = Color.red;

    public override void SetUP()
    {
        base.SetUP();

        isAlive = true;
        isFreeze = false;

        spriteRenderer = GetComponent<SpriteRenderer>();

        energy = maxEnergy;

        UpdateSpriteColorBasedOnHealth();
    }

    public virtual void Move(Vector2 direction)
    {
        if (isFreeze)
        {
            isFreeze = false;
            return;
        }

        if (mapGenerator == null) return;

        int toX = positionX + (int)direction.x;
        int toY = positionY + (int)direction.y;

        Identity target = mapGenerator.GetMapData(toX, toY);

        // 🔥 FIX: เดินผ่านได้ ยกเว้นมีของจริง blocking
        if (target != null && !target.CompareTag("Floor"))
        {
            target.Hit(this);
            return;
        }

        UpdatePosition(toX, toY);
        TakeDamage(1);
    }

    public virtual void UpdatePosition(int toX, int toY)
    {
        if (mapGenerator == null) return;

        if (mapGenerator.mapdata != null &&
            positionX >= 0 && positionX < mapGenerator.mapdata.GetLength(0) &&
            positionY >= 0 && positionY < mapGenerator.mapdata.GetLength(1))
        {
            if (mapGenerator.mapdata[positionX, positionY] == this)
                mapGenerator.mapdata[positionX, positionY] = null;
        }

        positionX = toX;
        positionY = toY;

        transform.position = new Vector3(positionX, positionY, 0);

        if (mapGenerator.mapdata != null &&
            positionX >= 0 && positionX < mapGenerator.mapdata.GetLength(0) &&
            positionY >= 0 && positionY < mapGenerator.mapdata.GetLength(1))
        {
            mapGenerator.mapdata[positionX, positionY] = this;
        }
    }

    public virtual void TakeDamage(int Damage)
    {
        energy -= Damage;
        UpdateSpriteColorBasedOnHealth();
        CheckDead();
    }

    protected virtual void CheckDead()
    {
        if (energy <= 0)
        {
            if (mapGenerator != null)
                mapGenerator.mapdata[positionX, positionY] = null;

            Destroy(gameObject);
        }
    }

    protected void UpdateSpriteColorBasedOnHealth()
    {
        if (spriteRenderer == null) return;

        float hp = (float)energy / maxEnergy;

        if (hp > 0.66f) spriteRenderer.color = normalColor;
        else if (hp > 0.33f) spriteRenderer.color = damagedColor1;
        else spriteRenderer.color = damagedColor2;
    }
}