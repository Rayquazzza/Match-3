public readonly struct ClearStep : IBoardStep
{
    public readonly Piece[] Pieces;
    public readonly int[] PieceScores; // calculé par BoardEngine
    public readonly int TotalScore;    // somme calculée par BoardEngine

    public ClearStep(Piece[] pieces, int[] pieceScores, int totalScore)
    {
        Pieces = pieces;
        PieceScores = pieceScores;
        TotalScore = totalScore;
    }
}