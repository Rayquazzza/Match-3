
public readonly struct SwapStep : IBoardStep
{
    public readonly Piece PieceA, PieceB;
    public readonly Coord From, To;
    public readonly bool IsRevert;

    public SwapStep(Piece pieceA, Piece pieceB, Coord from, Coord to, bool isRevert)
    { PieceA = pieceA; PieceB = pieceB; From = from; To = to; IsRevert = isRevert; }
}
