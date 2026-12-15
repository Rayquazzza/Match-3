using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Match3/Items/SpecialCandy")]
public class SpecialCandyData : GridItemData
{
    public SpecialEffect effect;

    public override Piece CreatePiece(Coord coord)
    {
        throw new System.NotImplementedException();
    }
}
