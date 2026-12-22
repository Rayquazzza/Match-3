using UnityEngine;
public readonly struct PieceCleared
{
    public readonly Vector3 WorldPosition;
    public readonly int ScoreValue;

    public PieceCleared(Vector3 worldPosition, int scoreValue)
    {
        WorldPosition = worldPosition;
        ScoreValue = scoreValue;
    }
}
