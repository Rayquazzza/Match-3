
using Core.Events;
using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

public enum FlowState { Idle, Resolving, Shuffling, Ended }

public sealed class GameFlow : IEventListener<SwapRequested>, IEventListener<PlaybackFinished>
{
    private readonly BoardEngine _engine;
    private readonly LevelData _data;
    private bool _moveToConsume;

    private FlowState _state = FlowState.Idle;
    public FlowState State { get { return _state; } }
    public GameFlow(BoardEngine engine, LevelData data)
    {
        _engine = engine;
        _data = data;
    }

    public void Begin()
    {
        this.EventStartListening<SwapRequested>();
        this.EventStartListening<PlaybackFinished>();
    }

    public void Stop()
    {
        this.EventStopListening<SwapRequested>();
        this.EventStopListening<PlaybackFinished>();
    }

    //Swap Requested
    public void OnEvent(SwapRequested e)
    {
        Coord from = _engine.Find(e.Piece);
        if (from.IsNone) return;
        EngineResult result = _engine.TrySwap(from, from.Offset(e.Direction.x, e.Direction.y));
        if (result.Outcome == EngineOutcome.Rejected) return;

        _moveToConsume = result.Outcome == EngineOutcome.Resolved;
        Play(result.Steps, FlowState.Resolving);
    }

    private void Play(List<IBoardStep> steps, FlowState newState)
    {
        _state = newState;
        EventBus.Publish(new StepsReady(steps));
    }

    //PlaybackFinished
    public void OnEvent(PlaybackFinished eventType)
    {
        if (_moveToConsume)
        {
            _moveToConsume = false;
            //GameServiceLocator.Get<IMoveService>().UseMove();
        }
        _state = FlowState.Idle;
    }
}
