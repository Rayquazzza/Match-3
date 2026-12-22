

public sealed class Board
{
    private readonly Piece[,] _cells;
    private readonly Piece[,] _overlayCells;
    private readonly bool[,] _activeCells;


    public Piece[,] Cells { get { return _cells; } }
    public Piece[,] OverlayCells { get { return _overlayCells; } }

    public bool[,] ActiveCells { get { return _activeCells; } }

    public int Width { get; private set; }
    public int Height { get; private set; }

    //public List<IBoardStep> TrySwap(Coord a, Coord b)
    //{
    //    var steps = new List<IBoardStep>();
    //    // 1. swap, 2. cherche les matches
    //    // 3. si aucun : steps.Add(swap), steps.Add(swapBack), return
    //    // 4. sinon : boucle cascade
    //    //    steps.Add(new ClearStep(...));
    //    //    steps.Add(new FallStep(...)); ...
    //    //    jusqu'à ce qu'il n'y ait plus de match
    //    return steps;
    //}


    public Board(int width, int height, bool[,] activeMap = null)
    {
        Width = width;
        Height = height;

        _cells = new Piece[width, height];
        _overlayCells = new Piece[width, height];
        _activeCells = new bool[width, height];

        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                _activeCells[x, y] = activeMap == null || activeMap[x, y];
    }

    public bool InBounds(Coord c) { return c.X >= 0 && c.X < Width && c.Y >= 0 && c.Y < Height; }


    public bool IsActive(Coord c) { return InBounds(c) && _activeCells[c.X, c.Y]; }

    public Piece Get(Coord c)
    {
        if (!IsActive(c)) return null;
        return _cells[c.X, c.Y];
    }
    public Coord Get(Piece piece)
    {
        if (piece == null || !IsActive(piece.Coord)) return Coord.None;
        return piece.Coord;
    }

    public void Set(Coord c, Piece piece)
    {
        if (!IsActive(c)) return;
        _cells[c.X, c.Y] = piece;
        if (piece != null) piece.Coord = c; 
    }

    public void SetOverlay(Coord c, Piece piece) { if (IsActive(c)) _overlayCells[c.X, c.Y] = piece; }

    public OverlayPiece GetOverlay(Coord c)
    {
        if (!IsActive(c)) return null;
        return _overlayCells[c.X, c.Y] as OverlayPiece;
    }

    public bool HasOverlay(Coord c) => GetOverlay(c) != null;

    public void ClearOverlay(Coord c)
    {
        if (IsActive(c)) _overlayCells[c.X, c.Y] = null;
    }


    public void Swap(Coord a, Coord b)
    {
        Piece tmp = Get(a);
        Set(a, Get(b));
        Set(b, tmp);
    }

    public bool IsEmpty(Coord c) { return IsActive(c) && _cells[c.X, c.Y] == null; }

    public void Clear()
    {
        for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++) { _cells[x, y] = null; }
    }

    public void ClearCell(Coord c)
    {
        _cells[c.X, c.Y] = null;
    }
}