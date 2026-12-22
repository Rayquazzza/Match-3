using UnityEngine;

public readonly struct ScoreAdded
{
    public readonly int Amount;
    public readonly Vector3 WorldPosition; 

    public ScoreAdded(int amount, Vector3 worldPosition)
    {
        Amount = amount;
        WorldPosition = worldPosition;
    }
}