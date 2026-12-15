public readonly struct FallStep : IBoardStep
{
    public readonly Coord From, To;
    public readonly Piece ItemToMove;

    public FallStep(Coord from, Coord to, Piece itemToMove)
    {
        From = from;
        To = to;
        ItemToMove = itemToMove;
    }
}