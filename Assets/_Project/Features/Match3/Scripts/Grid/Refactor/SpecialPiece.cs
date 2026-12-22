public sealed class SpecialPiece : Piece
{
    public PieceEffect Effect { get; }
    public bool TriggersOnSwap => Effect != null && Effect.TriggersOnSwap;

    public SpecialPiece(SpecialCandyData data, Coord coord) : base(data, coord)
    {
        Effect = data.effect;
    }
}
