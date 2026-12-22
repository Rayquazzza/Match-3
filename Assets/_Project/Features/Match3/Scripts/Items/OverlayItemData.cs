using UnityEngine;

[CreateAssetMenu(menuName = "Match3/Items/OverlayItem")]
public class OverlayItemData : GridItemData
{
    public int health = 1;
    public int scoreValue = 0;
    public bool blocksMovement;

    public override Piece CreatePiece(Coord coord)
    {
        return new OverlayPiece(this, coord);
    }
}