using Core.Events;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public sealed class BoardPresenter : MonoBehaviour, IEventListener<StepsReady>
{
    [Header("Durations")]
    [SerializeField] private float swapDuration = 0.2f;
    [SerializeField] private float clearDuration = 0.2f;
    [SerializeField] private float fallDuration = 0.5f;   
    [SerializeField] private float popDuration = 0.3f;    
    [SerializeField] private float appearDuration = 0.3f;
    [SerializeField] private float shuffleDuration = 0.5f;

    private readonly Dictionary<Piece, BasePieceView> _views = new Dictionary<Piece, BasePieceView>();
    private readonly Dictionary<OverlayPiece, OverlayPieceView> _overlays = new Dictionary<OverlayPiece, OverlayPieceView>();

    private BoardLayout _layout;
    private IPoolingService _pool;
    private Coroutine playback;

    private readonly Queue<IReadOnlyList<IBoardStep>> _queue = new Queue<IReadOnlyList<IBoardStep>>();


    private void OnEnable()
    {
        this.EventStartListening();
    }

    private void OnDisable()
    {
        this.EventStopListening();
        Clear();
    }
    public void Show(Board board, LevelData levelData, BoardLayout layout)
    {
        _layout = layout;
        _pool = GameServiceLocator.Get<IPoolingService>();

        for (int x = 0; x < board.Width; x++)
        {
            for (int y = 0; y < board.Height; y++)
            {
                Coord coord = new Coord(x, y);
                Piece piece = board.Get(coord);

                if (piece != null)
                {
                    Vector3 worldPos = _layout.ToWorld(coord);
                    BasePieceView view = SpawnView(piece, worldPos, playAppear: true);                    
                }

                OverlayPiece overlay = board.GetOverlay(coord);
                if (overlay != null)
                {
                    SpawnOverlayView(overlay, _layout.ToWorld(coord));
                }
            }
        }
    }

    public void Clear()
    {
        StopAllCoroutines();
        playback = null;
        _queue.Clear();
        DOTween.Kill(this);

        if (_pool == null) return;
        foreach (BasePieceView v in _views.Values) ReturnToPool(v.gameObject);

        _views.Clear();
        foreach (OverlayPieceView o in _overlays.Values) ReturnToPool(o.gameObject);
        _overlays.Clear();
    }

    private void Release(BasePieceView v)
    {
        _views.Remove(v.BasePiece);
        ReturnToPool(v.gameObject);
    }

    private static void ReturnToPool(GameObject go)
    {
        go.transform.DOKill();
        PoolMember member = go.GetComponent<PoolMember>();
        if (member != null) member.ReturnToPool();
        else go.SetActive(false);
    }

    private BasePieceView SpawnView(Piece piece, Vector3 worldPos, bool playAppear)
    {
        BasePieceView view = InstantiatePooledView<BasePieceView>(piece, worldPos, playAppear);
        _views.Add(piece, view);
        return view;
    }

    private OverlayPieceView SpawnOverlayView(OverlayPiece overlay, Vector3 worldPos, bool playAppear = true)
    {
        OverlayPieceView view = InstantiatePooledView<OverlayPieceView>(overlay, worldPos, playAppear);
        _overlays.Add(overlay, view);
        return view;
    }

    private TView InstantiatePooledView<TView>(Piece piece, Vector3 worldPos, bool playAppear) where TView : BasePieceView
    {
        GridItemData data = piece.GetItemType();
        GameObject go = _pool.GetFromPool(data.prefab, worldPos, Quaternion.identity);
        go.transform.DOKill();
        go.transform.localScale = Vector3.one;
        go.transform.SetParent(transform);

        TView view = go.GetComponent<TView>();
        view.BindBase(piece);
        if (playAppear) view.Appear(appearDuration);
        return view;
    }

    // On StepsReady
    public void OnEvent(StepsReady e)
    {
        _queue.Enqueue(e.Steps);

        if (playback == null) playback = StartCoroutine(PlayQueue());
    }

    private IEnumerator PlayQueue()
    {
        while (_queue.Count > 0)
        {
            yield return PlaySteps(_queue.Dequeue());

            EventBus.Publish(new PlaybackFinished());
        }
        playback = null;
    }

    private IEnumerator PlaySteps(IReadOnlyList<IBoardStep> steps)
    {
        Debug.Log($"[PlaySteps] ({steps.Count}) : " + string.Join(" -> ", Enumerable.Select(steps, s => s.GetType().Name)));
        int i = 0;
        while (i < steps.Count)
        {
            // 1. Chute des bonbons existants (GridShifter -> Ease.OutBounce sur 0.5s)
            if (steps[i] is FallStep)
            {
                Sequence fallBatch = DOTween.Sequence().SetId(this);
                int j = i;

                while (j < steps.Count && steps[j] is FallStep fall)
                {
                    if (_views.TryGetValue(fall.ItemToMove, out BasePieceView view))
                    {
                        view.transform.DOKill();
                        fallBatch.Insert(0f, view.transform.DOMove(_layout.ToWorld(fall.To), fallDuration).SetEase(Ease.OutBounce));
                    }
                    j++;
                }

                yield return fallBatch.WaitForCompletion();
                i = j;
                continue;
            }

            // 2. Apparition sur place des nouveaux bonbons (RefillGridRoutine -> 0.3s)
            if (steps[i] is SpawnStep)
            {
                Sequence spawnBatch = DOTween.Sequence().SetId(this);
                int j = i;

                while (j < steps.Count && steps[j] is SpawnStep spawn)
                {
                    Vector3 pos = _layout.ToWorld(spawn.Position); // <-- spawn.Position au lieu de spawn.Piece.Coord
                    BasePieceView view = SpawnView(spawn.Piece, pos, playAppear: false);
                    spawnBatch.Insert(0f, view.Appear(popDuration));
                    j++;
                }

                yield return spawnBatch.WaitForCompletion();
                yield return null;

                i = j;
                continue;
            }

            // 3. SwapStep / ClearStep
            yield return PlayStep(steps[i]);
            i++;
        }
    }

    private IEnumerator PlayStep(IBoardStep step)
    {
        if (step is SwapStep swapStep) return PlaySwap(swapStep);
        if (step is ClearStep clearStep) return PlayClear(clearStep);
        if (step is OverlayStep overlayStep) return PlayOverlay(overlayStep);
        if (step is DamageStep damageStep) return PlayDamage(damageStep);
        if (step is EffectStep effectStep) return PlayEffect(effectStep);
        //if (s is ShuffleStep) return PlayShuffle((ShuffleStep)s);
        return Nothing();
    }

    private IEnumerator PlayEffect(EffectStep step)
    {
        if (!_views.TryGetValue(step.Source, out BasePieceView view) || view is not SpecialPieceView specialView)
            yield break;

        var targetWorlds = new List<Vector3>(step.Targets.Length);
        foreach (Coord c in step.Targets)
            targetWorlds.Add(_layout.ToWorld(c));

        yield return specialView.PlayEffect(targetWorlds);
    }

    private IEnumerator Nothing()
    {
        yield break;
    }

    private IEnumerator PlayDamage(DamageStep step)
    {
        if (!_views.TryGetValue(step.Piece, out BasePieceView view)) yield break;

        view.transform.DOKill();

        if (step.IsDestroyed)
        {
            if (step.ScoreValue > 0)
                EventBus.Publish(new PieceCleared(view.transform.position, step.ScoreValue));

            yield return view.Disappear(clearDuration).WaitForCompletion();
            Release(view);
        }
        else if (view is IDamageableView damageableView)
        {
            yield return damageableView.PlayDamage(step.RemainingHealth).WaitForCompletion();
        }
    }

    private IEnumerator PlayClear(ClearStep step)
    {
        Sequence seq = DOTween.Sequence().SetId(this);
        var cleared = new List<BasePieceView>();

        for (int i = 0; i < step.Pieces.Length; i++)
        {
            Piece piece = step.Pieces[i];
            if (!_views.TryGetValue(piece, out BasePieceView v)) continue;

            v.transform.DOKill();
            seq.Insert(0f, v.Disappear(clearDuration));
            cleared.Add(v);
            EventBus.Publish(new PieceCleared(v.transform.position, step.PieceScores[i]));
        }
        if (cleared.Count == 0) { seq.Kill(); yield break; }

        yield return seq.WaitForCompletion();

        foreach (BasePieceView v in cleared) Release(v);
    }

    private IEnumerator PlaySwap(SwapStep step)
    {
        if (!_views.TryGetValue(step.PieceA, out BasePieceView a) || !_views.TryGetValue(step.PieceB, out BasePieceView b))
            yield break;

        EventBus.Publish(new SwapPlayed(step.IsRevert));

        Sequence seq = DOTween.Sequence().SetId(this);
        seq.Insert(0f, a.transform.DOMove(_layout.ToWorld(step.To), swapDuration).SetEase(Ease.OutQuad));
        seq.Insert(0f, b.transform.DOMove(_layout.ToWorld(step.From), swapDuration).SetEase(Ease.OutQuad));
        yield return seq.WaitForCompletion();
    }

    private IEnumerator PlayOverlay(OverlayStep step)
    {
        if (!_overlays.TryGetValue(step.Overlay, out OverlayPieceView view)) yield break;

        view.transform.DOKill(true);

        if (step.IsDestroyed)
        {
            yield return view.Disappear(clearDuration).WaitForCompletion();
            _overlays.Remove(step.Overlay);
            ReturnToPool(view.gameObject);
        }
        else
        {
            yield return view.PlayDamage(step.RemainingHealth).WaitForCompletion();
        }
    }
}
