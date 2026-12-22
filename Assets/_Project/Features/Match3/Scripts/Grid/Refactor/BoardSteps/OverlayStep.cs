using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct OverlayStep : IBoardStep
{
    public readonly OverlayPiece Overlay;
    public readonly Coord Coord;
    public readonly int RemainingHealth;
    public readonly bool IsDestroyed;

    public OverlayStep(OverlayPiece overlay, Coord coord, int remainingHealth, bool isDestroyed)
    {
        Overlay = overlay;
        Coord = coord;
        RemainingHealth = remainingHealth;
        IsDestroyed = isDestroyed;
    }
}
