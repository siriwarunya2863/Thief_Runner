using System.Numerics;

public interface IDamageable
{
    void TakeDamage(int amount, Vector2 fromPosition);
}
