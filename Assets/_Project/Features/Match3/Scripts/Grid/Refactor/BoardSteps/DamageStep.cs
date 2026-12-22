public struct DamageStep : IBoardStep
{
    public readonly Piece Piece;
    public readonly Coord Coord;
    public readonly int RemainingHealth;
    public readonly bool IsDestroyed;
    public readonly int ScoreValue;

    public DamageStep(Piece piece, Coord coord, int remainingHealth, bool isDestroyed, int scoreValue)
    {
        Piece = piece;
        Coord = coord;
        RemainingHealth = remainingHealth;
        IsDestroyed = isDestroyed;
        ScoreValue = scoreValue;
    }
}