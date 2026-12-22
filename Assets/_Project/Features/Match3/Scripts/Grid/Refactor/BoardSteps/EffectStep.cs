public readonly struct EffectStep : IBoardStep
{
    public readonly Piece Source;
    public readonly Coord Origin;
    public readonly Coord[] Targets;

    public EffectStep(Piece source, Coord origin, Coord[] targets)
    {
        Source = source;
        Origin = origin;
        Targets = targets;
    }
}