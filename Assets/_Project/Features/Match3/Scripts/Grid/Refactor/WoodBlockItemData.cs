using UnityEngine;

[CreateAssetMenu(menuName = "Match3/Items/WoodBlock")]
public sealed class WoodBlockItemData : GridItemData
{
    public int maxHealth = 2;
    public int scoreValue = 200;

    public override Piece CreatePiece(Coord coord)
    {
        return new WoodBlockPiece(this, coord);
    }
}
