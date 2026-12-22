using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpecialPieceView : PieceView<SpecialPiece>
{
    public virtual IEnumerator PlayEffect(List<Vector3> targets)
    {
        yield break;
    }
}