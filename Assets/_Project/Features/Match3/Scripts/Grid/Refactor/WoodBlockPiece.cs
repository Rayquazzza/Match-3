using System;

public sealed class WoodBlockPiece : Piece, IDamageable
{
    public int MaxHealth { get; }
    public int Health { get; private set; }
    public int ScoreValue { get; }

    public WoodBlockPiece(WoodBlockItemData data, Coord coord) : base(data, coord)
    {
        MaxHealth = data.maxHealth;
        Health = data.maxHealth;
        ScoreValue = data.scoreValue;
    }

    public bool TakeDamage(int amount = 1)
    {
        Health = Math.Max(0, Health - amount);
        return Health == 0;
    }
}