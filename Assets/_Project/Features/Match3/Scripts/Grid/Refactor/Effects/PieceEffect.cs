using System.Collections.Generic;
using UnityEngine;

public abstract class PieceEffect : ScriptableObject
{
    public virtual bool TriggersOnSwap => false;
    public abstract List<Coord> GetAffectedCoords(Board board, Coord origin, Piece swappedWith = null);
}
