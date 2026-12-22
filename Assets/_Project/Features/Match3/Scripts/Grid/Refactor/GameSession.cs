using Core.Events;
using System;
using System.Collections.Generic;

public enum SessionState { Idle, Resolving, Shuffling, Ended }

public sealed class GameSession : IEventListener<SwapRequested>, IEventListener<PlaybackFinished>
{
    private readonly BoardEngine _engine;
    private readonly LevelData _data;
    private bool _moveToConsume;
    private int _remainingMoves;
    private int _score;

    public SessionState State { get; private set; } = SessionState.Idle;
    public int RemainingMoves => _remainingMoves;
    public int Score => _score;

    public event Action OutOfMoves;

    public GameSession(BoardEngine engine, LevelData data)
    {
        _engine = engine;
        _data = data;
        _remainingMoves = data != null ? data.maxMoves : 0;
        _score = 0;
    }

    public void Begin()
    {
        this.EventStartListening<SwapRequested>();
        this.EventStartListening<PlaybackFinished>();

        EventBus.Publish(new LevelStarted(_data));
        EventBus.Publish(new MovesChanged(_remainingMoves));
        EventBus.Publish(new ScoreChanged(_score));
    }

    public void Stop()
    {
        this.EventStopListening<SwapRequested>();
        this.EventStopListening<PlaybackFinished>();
    }

    //Swap Requested
    public void OnEvent(SwapRequested e)
    {
        if (State != SessionState.Idle) return;

        Coord from = _engine.Find(e.Piece);
        if (from.IsNone) return;
        EngineResult result = _engine.TrySwap(from, from.Offset(e.Direction.x, e.Direction.y));
        if (result.Outcome == EngineOutcome.Rejected) return;

        foreach (IBoardStep step in result.Steps)
        {
            if (step is ClearStep clear)
                _score += clear.TotalScore;
        }

        _moveToConsume = result.Outcome == EngineOutcome.Resolved;
        Play(result.Steps, SessionState.Resolving);
    }

    private void Play(List<IBoardStep> steps, SessionState newState)
    {
        State = newState;
        EventBus.Publish(new StepsReady(steps));
    }

    //PlaybackFinished
    public void OnEvent(PlaybackFinished eventType)
    {
        if (_moveToConsume)
        {
            _moveToConsume = false;
            _remainingMoves--;
            EventBus.Publish(new MovesChanged(_remainingMoves));

            if (_remainingMoves <= 0)
            {
                State = SessionState.Ended;
                OutOfMoves?.Invoke();
                return;
            }
        }

        EventBus.Publish(new ScoreChanged(_score));
        State = SessionState.Idle;
    }

}
