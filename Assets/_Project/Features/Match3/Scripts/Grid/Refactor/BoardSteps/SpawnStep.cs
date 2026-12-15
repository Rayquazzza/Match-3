
public readonly struct SpawnStep : IBoardStep
{
    public readonly GridItemData Data;
    public readonly Coord Position;
    public readonly Piece Piece;

    public SpawnStep(Coord positon, GridItemData data, Piece piece) { Position = positon; Data = data; Piece = piece; }
}
