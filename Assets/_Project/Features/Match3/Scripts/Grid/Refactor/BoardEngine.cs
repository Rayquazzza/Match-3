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

public readonly struct PendingSpecialSpawn
{
    public readonly Coord Position;
    public readonly GridItemData Data;

    public PendingSpecialSpawn(Coord position, GridItemData data)
    {
        Position = position;
        Data = data;
    }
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
    private readonly IReadOnlyList<MatchPattern> _patterns = new List<MatchPattern>();

    private static readonly Coord[] Neighbors = { new Coord(1, 0), new Coord(-1, 0), new Coord(0, 1), new Coord(0, -1) };


    public Board Board { get; private set; }

    public LevelData LevelData { get; private set; }

    public BoardEngine(Board board, LevelData data, List<MatchPattern> patterns)
    {
        Board = board;
        LevelData = data;
        _patterns = patterns;

        GenerateGrid();
    }

    private void GenerateGrid()
    {
        List<CandyItemData> allTypes = LevelData.availableCandies
            .Where(item => item != null)
            .ToList();

        // Passe 1 : poser d'abord toutes les pièces fixes et les overlays
        for (int x = 0; x < Board.Width; x++)
        {
            for (int y = 0; y < Board.Height; y++)
            {
                var slotData = LevelData.grid[y * Board.Width + x];
                if (!slotData.isValid) continue;

                if (slotData.baseItem != null)
                    SpawnItem(x, y, slotData.baseItem);

                if (slotData.overlayItem != null)
                    SpawnOverlay(x, y, slotData.overlayItem);
            }
        }

        // Passe 2 : remplir les cases Random en tenant compte de toutes les pièces déjà présentes
        for (int x = 0; x < Board.Width; x++)
        {
            for (int y = 0; y < Board.Height; y++)
            {
                var slotData = LevelData.grid[y * Board.Width + x];
                if (!slotData.isValid || slotData.baseItem != null) continue;

                List<CandyItemData> possibleCandies = GetValidRandomCandies(x, y, allTypes);
                CandyItemData chosenType = possibleCandies.Count > 0
                    ? possibleCandies[_random.Next(0, possibleCandies.Count)]
                    : allTypes[_random.Next(0, allTypes.Count)];

                SpawnCandy(x, y, chosenType);
            }
        }
    }

    private void SpawnOverlay(int x, int y, OverlayItemData overlayData)
    {
        Coord coord = new Coord(x, y);
        if (!Board.InBounds(coord) || Board.HasOverlay(coord)) return;

        Board.SetOverlay(coord, overlayData.CreatePiece(coord));

    }

    private void SpawnCandy(int x, int y, CandyItemData candyData)
    {
        if (!Board.InBounds(new Coord(x, y)) || Board.Cells[x, y] != null) return;

        Board.Set(new Coord(x, y), new CandyPiece(candyData, new Coord(x, y)));
    }

    private void SpawnItem(int x, int y, GridItemData itemData)
    {
        if (!Board.InBounds(new Coord(x, y)) || Board.Cells[x, y] != null) return;

        Board.Set(new Coord(x, y), itemData.CreatePiece(new Coord(x, y)));
    }

    private List<CandyItemData> GetValidRandomCandies(int x, int y, List<CandyItemData> pool)
    {
        List<CandyItemData> possible = new List<CandyItemData>(pool);

        RemoveIfPairMatches(possible, x - 2, y, x - 1, y);
        RemoveIfPairMatches(possible, x - 1, y, x + 1, y);
        RemoveIfPairMatches(possible, x + 1, y, x + 2, y);

        RemoveIfPairMatches(possible, x, y - 2, x, y - 1);
        RemoveIfPairMatches(possible, x, y - 1, x, y + 1);
        RemoveIfPairMatches(possible, x, y + 1, x, y + 2);

        return possible;
    }

    private void RemoveIfPairMatches(List<CandyItemData> possible, int x1, int y1, int x2, int y2)
    {
        Coord c1 = new Coord(x1, y1);
        Coord c2 = new Coord(x2, y2);
        if (!Board.InBounds(c1) || !Board.InBounds(c2)) return;

        Piece p1 = Board.Get(c1);
        Piece p2 = Board.Get(c2);
        if (p1 == null || p2 == null) return;

        var type1 = p1.GetItemType();
        if (type1 == p2.GetItemType())
            possible.Remove(type1 as CandyItemData);
    }

    public bool CanSwap(Board board, Coord a, Coord b)
    {
        int d = Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
        if (d != 1) return false;
        Piece pa = board.Get(a), pb = board.Get(b);
        if (pa == null || pb == null) return false;
        if (!pa.IsMovable || !pb.IsMovable) return false;
        if (board.HasOverlay(a) || board.HasOverlay(b)) return false;
        return true;
    }

    public EngineResult TrySwap(Coord a, Coord b)
    {
        List<IBoardStep> steps = new List<IBoardStep>();

        if (!CanSwap(Board, a, b)) return new EngineResult(EngineOutcome.Rejected, steps);

        Piece pa = Board.Get(a), pb = Board.Get(b);
        Board.Swap(a, b);
        steps.Add(new SwapStep(pa, pb, a, b, false));
        _lastSwap = b;


        if (TryTriggerSwapSpecial(pa, pb, steps) || TryTriggerSwapSpecial(pb, pa, steps))
        {
            ShiftAndRefill(steps);
            ResolveAll(steps);
            return new EngineResult(EngineOutcome.Resolved, steps);
        }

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
        int combo = 1;
        while (true)
        {
            List<List<Piece>> allMatches = MatchFinder.GetDetailedMatches(Board);
            if (allMatches.Count == 0) break;

            HandleWaveClear(allMatches, steps, combo);
            ShiftAndRefill(steps);
            combo++;
        }
    }

    private void HandleWaveClear(List<List<Piece>> allMatches, List<IBoardStep> steps, int combo)
    {
        HashSet<Piece> uniquePieces = new HashSet<Piece>();
        List<PendingSpecialSpawn> specialsToSpawn = new List<PendingSpecialSpawn>();

        foreach (var match in allMatches)
        {
            foreach (var piece in match)
            {
                if (piece != null) uniquePieces.Add(piece);
            }

            MatchPattern pattern = FindBestPattern(match);
            if (pattern != null && pattern.patternData != null)
            {
                Coord spawnCoord = GetSpawnCoord(match);
                specialsToSpawn.Add(new PendingSpecialSpawn(spawnCoord, pattern.patternData));
            }
        }

        if (uniquePieces.Count == 0) return;

        ClearPiecesWithChainReactions(uniquePieces, steps, combo);

        foreach (var spawn in specialsToSpawn)
        {
            if (Board.Get(spawn.Position) != null) continue;

            Piece specialPiece = spawn.Data.CreatePiece(spawn.Position);
            Board.Set(spawn.Position, specialPiece);
            steps.Add(new SpawnStep(spawn.Position, spawn.Data, specialPiece));
        }

        _lastSwap = Coord.None;
    }

    private Coord GetSpawnCoord(List<Piece> match)
    {
        foreach (var piece in match)
            if (piece.Coord == _lastSwap) return _lastSwap;

        return match[match.Count / 2].Coord;
    }


    private MatchPattern FindBestPattern(List<Piece> match)
    {
        MatchShape shape = MatchFinder.GetMatchShape(match);
        if (shape == MatchShape.None || _patterns == null) return null;

        return _patterns
            .Where(p => p != null && p.shape == shape && match.Count >= p.minCount)
            .OrderByDescending(p => p.priority)
            .FirstOrDefault();
    }

    private void ShiftAndRefill(List<IBoardStep> steps)
    {
        ShiftTilesDownRoutine(steps);
        RefillGridRoutine(steps);
    }   

    private void ShiftTilesDownRoutine(List<IBoardStep> steps)
    {
        for (int x = 0; x < Board.Width; x++)
        {
            for (int y = 1; y < Board.Height; y++)
            {
                Coord from = new Coord(x, y);
                Piece itemToMove = Board.Get(from);

                if (itemToMove != null && itemToMove.IsMovable && !Board.HasOverlay(from))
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
        Coord c = new Coord(x, y);
        if (!Board.IsEmpty(c)) return false;
        OverlayPiece overlay = Board.GetOverlay(c);
        return overlay == null || !overlay.BlocksMovement;
    }

    private void RefillGridRoutine(List<IBoardStep> steps)
    {
        for (int x = 0; x < Board.Width; x++)
        {
            for (int y = 0; y < Board.Height; y++)
            {
                if (Board.Cells[x, y] == null && Board.ActiveCells[x, y] == true)
                {
                    List<CandyItemData> candyTypeList = LevelData.availableCandies.Where(c => c != null).ToList();

                    CandyItemData chosenType = candyTypeList[_random.Next(0, candyTypeList.Count)];

                    Coord coord = new Coord(x, y);
                    Piece piece = new CandyPiece(chosenType, coord);
                    Board.Set(coord, piece);
                    steps.Add(new SpawnStep(new Coord(x, y), chosenType, piece));
                }
            }
        }

    }

    private bool TryTriggerSwapSpecial(Piece source, Piece other, List<IBoardStep> steps)
    {
        if (source is not SpecialPiece special || !special.TriggersOnSwap) return false;
        if (other is not CandyPiece) return false;

        List<Coord> targets = special.Effect.GetAffectedCoords(Board, source.Coord, other);
        steps.Add(new EffectStep(source, source.Coord, targets.ToArray()));

        var initialToClear = new List<Piece> { source, other };
        foreach (Coord c in targets)
        {
            Piece p = Board.Get(c);
            if (p != null) initialToClear.Add(p);
        }

        ClearPiecesWithChainReactions(initialToClear, steps, 1);
        return true;
    }

    private void ClearPiecesWithChainReactions(IEnumerable<Piece> initialPieces, List<IBoardStep> steps, int combo = 1)
    {
        var toClear = new HashSet<Piece>();
        var toDamage = new HashSet<Piece>();
        var queue = new Queue<Piece>(initialPieces);

        while (queue.Count > 0)
        {
            Piece current = queue.Dequeue();
            if (current == null) continue;

            if (current is IDamageable)
            {
                toDamage.Add(current);
                continue;
            }

            if (!toClear.Add(current)) continue;

            if (current is SpecialPiece special && !special.TriggersOnSwap)
            {
                List<Coord> extraTargets = special.Effect.GetAffectedCoords(Board, current.Coord);
                steps.Add(new EffectStep(current, current.Coord, extraTargets.ToArray()));

                foreach (Coord c in extraTargets)
                {
                    Piece hit = Board.Get(c);
                    if (hit != null && !toClear.Contains(hit)) queue.Enqueue(hit);
                }
            }
        }

        // 1. Dégâts overlays + suppression des pièces détruites
        var clearedPieces = new List<Piece>(toClear.Count);
        foreach (Piece p in toClear)
        {
            OverlayPiece overlay = Board.GetOverlay(p.Coord);
            if (overlay != null)
            {
                bool destroyed = overlay.TakeDamage();
                if (destroyed) Board.ClearOverlay(p.Coord);
                steps.Add(new OverlayStep(overlay, p.Coord, overlay.Health, destroyed));

                // Décommente si un overlay non cassé doit protéger le bonbon en dessous
                // if (!destroyed) continue;
            }

            Board.Set(p.Coord, null);
            clearedPieces.Add(p);
        }

        // 2. ClearStep (scores des bonbons et spéciaux réellement détruits)
        if (clearedPieces.Count > 0)
        {
            int[] pieceScores = new int[clearedPieces.Count];
            int totalScore = 0;

            for (int i = 0; i < clearedPieces.Count; i++)
            {
                int baseScore = clearedPieces[i].GetItemType() is CandyItemData candy ? candy.scoreValue : 50;
                int score = baseScore * combo;
                pieceScores[i] = score;
                totalScore += score;
            }

            steps.Add(new ClearStep(clearedPieces.ToArray(), pieceScores, totalScore));
        }

        // 3. Collecte des IDamageable voisins (dédupliqués avec ceux touchés par un spécial)
        CollectAdjacentDamageables(toClear, toDamage);

        // 4. Un seul appel TakeDamage() par obstacle pour toute la vague
        ApplyDamage(toDamage, steps);
    }

    private void CollectAdjacentDamageables(IEnumerable<Piece> affectedPieces, HashSet<Piece> toDamage)
    {
        foreach (Piece p in affectedPieces)
        {
            foreach (Coord dir in Neighbors)
            {
                Coord nCoord = new Coord(p.Coord.X + dir.X, p.Coord.Y + dir.Y);
                if (!Board.InBounds(nCoord)) continue;

                Piece neighbor = Board.Get(nCoord);
                if (neighbor is IDamageable)
                    toDamage.Add(neighbor);
            }
        }
    }

    private void ApplyDamage(HashSet<Piece> toDamage, List<IBoardStep> steps)
    {
        foreach (Piece piece in toDamage)
        {
            var damageable = (IDamageable)piece;
            bool destroyed = damageable.TakeDamage();
            if (destroyed) Board.Set(piece.Coord, null);

            steps.Add(new DamageStep(
                piece,
                piece.Coord,
                damageable.Health,
                destroyed,
                destroyed ? damageable.ScoreValue : 0
            ));
        }
    }

    public Piece Find(int x, int y)
    {
        return Board.Get(new Coord(x, y));
    }

    public Coord Find(Piece piece)
    {
        return Board.Get(piece);
    }
}
