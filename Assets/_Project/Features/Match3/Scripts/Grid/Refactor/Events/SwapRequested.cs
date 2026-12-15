using UnityEngine;

public readonly struct SwapRequested
{
    public readonly Piece Piece;
    public readonly Vector2Int Direction;
    public SwapRequested(Piece piece, Vector2Int direction) { Piece = piece; Direction = direction; }
}
