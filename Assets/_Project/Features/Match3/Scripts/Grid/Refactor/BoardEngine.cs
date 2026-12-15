using System;
using System.Collections.Generic;
using System.Linq;

public enum EngineOutcome
{
    /// <summary>Swap illégal : rien ne s'est passé, aucun step.</summary>
    Rejected,
    /// <summary>Swap légal mais sans effet : aller-retour à animer, le coup n'est pas consommé.</summary>
    Failed,
    /// <summary>Le coup a été joué : les steps décrivent toute la résolution.</summary>
    Resolved

}
public sealed class EngineResult
{
    public readonly EngineOutcome Outcome;
    public readonly List<IBoardStep> Steps;
    public EngineResult(EngineOutcome outcome, List<IBoardStep> steps) { Outcome = outcome; Steps = steps; }
}

public sealed class BoardEngine 
{
    private const int MaxCascades = 100;
    private const int MaxWaves = 64;

    private Coord _lastSwap = Coord.None;

    Random _random = new Random();


    public Board Board { get; private set; }

    public LevelData LevelData { get; private set; }

    public BoardEngine(Board board, LevelData data) 
    {
        Board = board;
        LevelData = data;

        GenerateGrid();
    }

    private void GenerateGrid()
    {
        List<CandyItemData> allTypes = new List<CandyItemData>();

        foreach (var item in LevelData.availableCandies)
        {
            if (item != null)
            {
                allTypes.Add(item);
            }
        }

        for (int x = 0; x < Board.Width; x++)
        {
            for (int y = 0; y < Board.Height; y++)
            {
                int dataIndex = y * Board.Width + x;
                var slotData = LevelData.grid[dataIndex];

                if (!slotData.isValid) continue;

                if (slotData.baseItem != null)
                {
                    SpawnItem(x, y, slotData.baseItem);
                }
                else
                {
                    List<CandyItemData> possibleCandies = GetValidRandomCandies(x, y, allTypes);
                    CandyItemData chosenType = possibleCandies[_random.Next(0, possibleCandies.Count)];

                    SpawnCandy(x, y, chosenType);
                }

                if (slotData.overlayItem != null)
                {
                    SpawnOverlay(x, y, slotData.overlayItem);
                }
            }
        }
    }

    private void SpawnOverlay(int x, int y, OverlayItemData overlayData)
    {
        if (!Board.InBounds(new Coord(x, y)) || Board.OverlayCells[x, y] != null) return;

        //Board.SetOverlay(new Coord(x, y), new Piece(overlayData, new Coord(x, y)));

    }

    private void SpawnCandy(int x, int y, CandyItemData candyData)
    {
        if (!Board.InBounds(new Coord(x,y)) || Board.Cells[x, y] != null) return;

        Board.Set(new Coord(x, y), new CandyPiece(candyData, new Coord(x, y)));
    }

    private void SpawnItem(int x, int y, GridItemData itemData)
    {
        if (!Board.InBounds(new Coord(x, y)) || Board.Cells[x, y] != null) return;
       
        Board.Set(new Coord(x,y), itemData.CreatePiece(new Coord(x, y)));
    }

    private List<CandyItemData> GetValidRandomCandies(int x, int y, List<CandyItemData> pool)
    {
        List<CandyItemData> possible = new List<CandyItemData>(pool);

        if (x >= 2)
        {
            var item1 = Board.Cells[x - 1, y];
            var item2 = Board.Cells[x - 2, y];
            if (item1 != null && item2 != null)
            {
                var type1 = item1.GetItemType();
                if (type1 == item2.GetItemType()) possible.Remove(type1 as CandyItemData);
            }
        }

        if (y >= 2)
        {
            var item1 = Board.Cells[x, y - 1];
            var item2 = Board.Cells[x, y - 2];
            if (item1 != null && item2 != null)
            {
                var type1 = item1.GetItemType();
                if (type1 == item2.GetItemType()) possible.Remove(type1 as CandyItemData);
            }
        }

        return possible;
    }

    public bool CanSwap(Board board, Coord a, Coord b)
    {
        int d = Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
        if (d != 1) return false;
        Piece pa = board.Get(a), pb = board.Get(b);
        if (pa == null || pb == null) return false;
        if (!pa.IsMovable || !pb.IsMovable) return false;
        //if (board.HasIce(a) || board.HasIce(b)) return false;
        return true;
    }

    public EngineResult TrySwap(Coord a, Coord b)
    {
        List<IBoardStep> steps =  new List<IBoardStep>();

        if (!CanSwap(Board, a, b)) return new EngineResult(EngineOutcome.Rejected, steps);

        Piece pa = Board.Get(a), pb = Board.Get(b);
        Board.Swap(a, b);
        steps.Add(new SwapStep(pa, pb, a, b, false));
        _lastSwap = b;


        if (!MatchFinder.HasAnyMatch(Board))
        {
            Board.Swap(a, b);
            steps.Add(new SwapStep(pa, pb, b, a, true));
            return new EngineResult(EngineOutcome.Failed, steps);
        }

        ResolveAll(steps);
        return new EngineResult(EngineOutcome.Resolved, steps);
    }

    private void ResolveAll(List<IBoardStep> steps)
    {
        while (true)
        {
            List<List<Piece>> allMatches = MatchFinder.GetDetailedMatches(Board);
            if (allMatches.Count == 0) break;

            HandleWaveClear(allMatches, steps);
            ShiftAndRefill(steps);
        }
    }

    private void HandleWaveClear(List<List<Piece>> allMatches, List<IBoardStep> steps)
    {
        HashSet<Piece> uniquePieces = new HashSet<Piece>();
        foreach (var match in allMatches)
        {
            foreach (var piece in match)
            {
                if (piece != null) uniquePieces.Add(piece);
            }
        }

        if (uniquePieces.Count == 0) return;

        foreach (Piece c in uniquePieces)
        {
            NotifyNeighbors(c);
            Board.Set(c.Coord, null);
        }

        steps.Add(new ClearStep(uniquePieces.ToArray()));
    }

    private void ShiftAndRefill(List<IBoardStep> steps)
    {
        ShiftTilesDownRoutine(steps);
        RefillGridRoutine(steps);
    }

    private void NotifyNeighbors(Piece c)
    {
        //throw new NotImplementedException();
    }

    private void ShiftTilesDownRoutine(List<IBoardStep> steps)
    {
        for (int x = 0; x < Board.Width; x++)
        {
            for (int y = 1; y < Board.Height; y++)
            {
                Coord from = new Coord(x, y);
                Piece itemToMove = Board.Get(from);

                if (itemToMove != null && itemToMove.IsMovable)
                {
                    int targetY = y;
                    while (targetY > 0 && CanFallInto(x, targetY - 1))
                    {
                        targetY--;
                    }

                    if (targetY != y)
                    {
                        Coord to = new Coord(x, targetY);
                        Board.Set(to, itemToMove); 
                        Board.Set(from, null);
                        steps.Add(new FallStep(from, to, itemToMove));
                    }
                }
            }
        }
    }
    private bool CanFallInto(int x, int y)
    {
        return Board.IsEmpty(new Coord(x, y));
    }

    private void RefillGridRoutine(List<IBoardStep> steps)
    {
        for (int x = 0; x < Board.Width; x++)
        {
            for (int y = 0; y < Board.Height; y++)
            {
                if (Board.Cells[x, y] == null && Board.ActiveCells[x,y] == true)
                {
                    List<CandyItemData> candyTypeList = LevelData.availableCandies.Where(c => c != null).ToList();

                    CandyItemData chosenType = candyTypeList[_random.Next(0, candyTypeList.Count)];

                    Coord coord = new Coord(x,y);
                    Piece piece = new CandyPiece(chosenType, coord);
                    Board.Set(coord, piece);
                    steps.Add(new SpawnStep(new Coord(x,y),chosenType, piece));
                }
            }
        }

    }

    public Piece Find(int x, int y)
    {
        return Board.Get(new Coord(x,y));
    }

    public Coord Find(Piece piece)
    {
        return Board.Get(piece);
    }
}
