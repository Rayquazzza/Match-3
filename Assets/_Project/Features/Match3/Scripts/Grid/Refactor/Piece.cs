
using System;

public abstract class Piece
{
    protected readonly GridItemData _data;
    public Coord Coord { get;  set; }

    protected Piece(GridItemData data, Coord coord)
    {
        _data = data;
        Coord = coord;
    }

    public bool IsMovable => _data.isMovable;
    public bool IsMatchable => _data.isMatchable;
    public GridItemData GetItemType() => _data;
}
