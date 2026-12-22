using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Match3/Effects/ColorBomb")]
public sealed class ColorBombEffect : PieceEffect
{
    public override bool TriggersOnSwap => true;

    public override List<Coord> GetAffectedCoords(Board board, Coord origin, Piece swappedWith = null)
    {
        List<Coord> targets = new List<Coord>();
        if (swappedWith is not CandyPiece targetCandy) return targets;

        GridItemData targetType = targetCandy.GetItemType();
        for (int x = 0; x < board.Width; x++)
            for (int y = 0; y < board.Height; y++)
                if (board.Cells[x, y] is CandyPiece p && p.GetItemType() == targetType)
                    targets.Add(p.Coord);

        return targets;
    }
}