using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Match3/Items/CandyData")]
public sealed class CandyItemData : GridItemData
{
    public int scoreValue = 10;

    public override Piece CreatePiece(Coord coord)
    {
        return new CandyPiece(this,coord);
    }
}
