using System;

public class OverlayPiece : Piece, IDamageable
{
    public int MaxHealth { get; }
    public int Health { get; private set; }
    public int ScoreValue { get; }
    public bool BlocksMovement { get; private set; }

    public OverlayPiece(OverlayItemData data, Coord coord) : base(data, coord)
    {
        MaxHealth = data.health;
        Health = data.health;
        ScoreValue = data.scoreValue;
        BlocksMovement = data.blocksMovement;
    }

    public bool TakeDamage(int amount = 1)
    {
        Health = Math.Max(0, Health - amount);
        return Health == 0;
    }
}