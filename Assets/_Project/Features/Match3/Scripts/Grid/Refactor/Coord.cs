using System;

public readonly struct Coord : IEquatable<Coord>
{
    public readonly int X;
    public readonly int Y;

    public static readonly Coord None = new Coord(-1, -1);

    public Coord(int x, int y) { X = x; Y = y; }

    public bool IsNone { get { return X == -1 && Y == -1; } }

    public Coord Offset(int dx, int dy) { return new Coord(X + dx, Y + dy); }

    public bool Equals(Coord other) { return X == other.X && Y == other.Y; }
    public override bool Equals(object obj) { return obj is Coord && Equals((Coord)obj); }
    public override int GetHashCode() { return (X * 397) ^ Y; }
    public static bool operator ==(Coord a, Coord b) { return a.Equals(b); }
    public static bool operator !=(Coord a, Coord b) { return !a.Equals(b); }
    public override string ToString() { return "(" + X + "," + Y + ")"; }
}
