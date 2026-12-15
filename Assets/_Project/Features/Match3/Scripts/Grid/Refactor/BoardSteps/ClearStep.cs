
public readonly struct ClearStep : IBoardStep
{
    public readonly Piece[] Pieces;

    public ClearStep(Piece[] piece)
    {
        this.Pieces = piece;
    }
}
