using System.Collections.Generic;
using System.Linq;

public static class MatchFinder 
{
    public static List<Piece> GetAllMatches(Board b)
    {
        HashSet<Piece> matchesFound = new HashSet<Piece>();

        for (int y = 0; y < b.Height; y++)
        {   
            for (int x = 0; x < b.Width; x++)
            {
                Piece current = b.Cells[x, y];

                if (current == null || !current.IsMatchable) continue;

                GridItemData currentId = current.GetItemType();

                if (x < b.Width - 2)
                {
                    if (b.Cells[x + 1, y]?.GetItemType() == currentId && b.Cells[x + 2, y]?.GetItemType() == currentId)
                    {
                        matchesFound.Add(b.Cells[x, y]);
                        matchesFound.Add(b.Cells[x + 1, y]);
                        matchesFound.Add(b.Cells[x + 2, y]);
                    }
                }

                if (y < b.Height - 2)
                {
                    if (b.Cells[x, y + 1]?.GetItemType() == currentId && b.Cells[x, y + 2]?.GetItemType() == currentId)
                    {
                        matchesFound.Add(b.Cells[x, y]);
                        matchesFound.Add(b.Cells[x, y + 1]);
                        matchesFound.Add(b.Cells[x, y + 2]);
                    }
                }
            }
        }
        return new List<Piece>(matchesFound);
    }

    public static List<List<Piece>> GetDetailedMatches(Board b)
    {
        List<List<Piece>> horizontalMatches = new List<List<Piece>>();
        List<List<Piece>> verticalMatches = new List<List<Piece>>();

        for (int y = 0; y < b.Height; y++)
        {
            for (int x = 0; x < b.Width - 2; x++)
            {
                Piece c = b.Cells[x, y];
                if (c == null) continue;

                List<Piece> match = new List<Piece> { c };

                for (int i = x + 1; i < b.Width; i++)
                {
                    if (b.Cells[i, y]?.GetItemType() == c.GetItemType()) match.Add(b.Cells[i, y]);
                    else break;
                }
                if (match.Count >= 3)
                {
                    horizontalMatches.Add(match);
                    x += match.Count - 1;
                }
            }
        }

        for (int x = 0; x < b.Width; x++)
        {
            for (int y = 0; y < b.Height - 2; y++)
            {
                Piece c = b.Cells[x, y];
                if (c == null) continue;

                List<Piece> match = new List<Piece> { c };

                for (int i = y + 1; i < b.Height; i++)
                {
                    if (b.Cells[x, i]?.GetItemType() == c.GetItemType()) match.Add(b.Cells[x, i]);
                    else break;
                }
                if (match.Count >= 3)
                {
                    verticalMatches.Add(match);
                    y += match.Count - 1;
                }
            }
        }

        List<List<Piece>> combinedMatches = new List<List<Piece>>();


        foreach (var hMatch in horizontalMatches)
        {
            bool joined = false;

            foreach (var vMatch in verticalMatches)
            {
                if (hMatch.Any(item => vMatch.Contains(item)))
                {
                    combinedMatches.Add(hMatch.Union(vMatch).ToList());
                    verticalMatches.Remove(vMatch);
                    joined = true;
                    break;
                }
            }
            if (!joined) combinedMatches.Add(hMatch);
        }

        combinedMatches.AddRange(verticalMatches);

        return combinedMatches;
    }

    public static bool IsMovePossible(Board b)
    {
        for (int x = 0; x < b.Width; x++)
        {
            for (int y = 0; y < b.Height; y++)
            {
                if (b.Cells[x, y] == null || !b.Cells[x, y].IsMovable) continue;

                if (WouldMatchOccur(b, x, y, x + 1, y, b.Cells) || WouldMatchOccur(b, x, y, x, y + 1, b.Cells))
                    return true;
            }
        }
        return false;
    }

    private static bool WouldMatchOccur(Board b, int x1, int y1, int x2, int y2, Piece[,] allCandies)
    {
        if (x2 < 0 || x2 >= b.Width || y2 < 0 || y2 >= b.Height) return false;

        Piece item1 = allCandies[x1, y1];
        Piece item2 = allCandies[x2, y2];

        if (item1 == null || item2 == null) return false;

        if (!item1.IsMovable || !item2.IsMovable) return false;

        //if (b.HasOverlay(new Coord(x1, y1)) || b.HasOverlay(new Coord(x2, y2))) return false;

        GridItemData candyType1 = item1.GetItemType();
        GridItemData candyType2 = item2.GetItemType();

        return TestPos(b, x1, y1, candyType2, x2, y2, allCandies) ||
               TestPos(b, x2, y2, candyType1, x1, y1, allCandies);


    }

    private static bool TestPos(Board b, int x, int y, GridItemData candyType, int skipX, int skipY, Piece[,] allCandies)
    {
        return (Count(b, x, y, 1, 0, candyType, skipX, skipY, allCandies) + Count(b,x, y, -1, 0, candyType, skipX, skipY, allCandies) >= 2) ||
               (Count(b, x, y, 0, 1, candyType, skipX, skipY, allCandies) + Count(b, x, y, 0, -1, candyType, skipX, skipY, allCandies) >= 2);
    }

    private static int Count(Board b, int x, int y, int dx, int dy, GridItemData candyType, int skipX, int skipY, Piece[,] allCandies)
    {
        int count = 0;
        for (int i = 1; i < 3; i++)
        {
            int nx = x + dx * i, ny = y + dy * i;
            if (nx < 0 || nx >= b.Width || ny < 0 || ny >= b.Height || (nx == skipX && ny == skipY)) break;
            if (allCandies[nx, ny]?.GetItemType() == candyType) count++; else break;
        }
        return count;
    }

    public static bool HasAnyMatch(Board board)
    {
        return GetAllMatches(board).Count > 0;
    }

    public static MatchShape GetMatchShape(List<Piece> match)
    {
        if (match == null || match.Count < 4) return MatchShape.None;

        int minX = int.MaxValue, maxX = int.MinValue;
        int minY = int.MaxValue, maxY = int.MinValue;

        foreach (Piece p in match)
        {
            if (p.Coord.X < minX) minX = p.Coord.X;
            if (p.Coord.X > maxX) maxX = p.Coord.X;
            if (p.Coord.Y < minY) minY = p.Coord.Y;
            if (p.Coord.Y > maxY) maxY = p.Coord.Y;
        }

        int spanX = maxX - minX + 1;
        int spanY = maxY - minY + 1;

        // 5+ alignés sur une seule ligne ou colonne
        if (spanX >= 5 && spanY == 1) return MatchShape.FiveInLine;
        if (spanY >= 5 && spanX == 1) return MatchShape.FiveInLine;

        // L ou T (s'étend à la fois en X et en Y)
        if (spanX >= 3 && spanY >= 3) return MatchShape.LOrT;

        // 4 alignés
        if (spanX == 4 && spanY == 1) return MatchShape.FourHorizontal;
        if (spanY == 4 && spanX == 1) return MatchShape.FourVertical;

        return MatchShape.None;
    }
}
