using UnityEngine;

public readonly struct ScoreChanged 
{
    public readonly int Score;
    public ScoreChanged(int score) { Score = score; }
}
