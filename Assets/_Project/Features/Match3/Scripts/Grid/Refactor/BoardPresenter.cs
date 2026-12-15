using Core.Events;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Search;
using UnityEngine;

public sealed class BoardPresenter : MonoBehaviour, IEventListener<StepsReady>
{
    [Header("Durations")]
    [Header("Durations (calquées sur l'ancienne version)")]
    [SerializeField] private float swapDuration = 0.2f;
    [SerializeField] private float clearDuration = 0.2f;
    [SerializeField] private float fallDuration = 0.5f;   
    [SerializeField] private float popDuration = 0.3f;    
    [SerializeField] private float appearDuration = 0.3f;
    [SerializeField] private float shuffleDuration = 0.5f;

    private readonly Dictionary<Piece, BasePieceView> _views = new Dictionary<Piece, BasePieceView>();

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
        //foreach (GameObject o in overlays.Values) ReturnToPool(o);
        _views.Clear();
        //_overlays.Clear();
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
        GridItemData data = piece.GetItemType();
        GameObject go = _pool.GetFromPool(data.prefab, worldPos, Quaternion.identity);
        go.transform.DOKill();
        go.transform.localScale = Vector3.one;
        go.transform.SetParent(transform);

        BasePieceView view = go.GetComponent<BasePieceView>();
        view.BindBase(piece);
        if (playAppear) view.Appear(appearDuration);

        _views.Add(piece, view);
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
        Debug.Log($"[PlaySteps] ({steps.Count}) : " + string.Join(" -> ", System.Linq.Enumerable.Select(steps, s => s.GetType().Name)));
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

    //private void QueueDrop(Sequence batch, IBoardStep step)
    //{
    //    if (step is FallStep)
    //    {
    //        FallStep fall = (FallStep)step;
    //        PieceView view;
    //        if (!_views.TryGetValue(fall.ItemToMove, out view)) return;
    //        batch.Insert(0f, view.transform.DOMove(_layout.ToWorld(fall.To), fallDuration).SetEase(Ease.OutQuad));
    //    }
    //    else if (step is SpawnStep spawn)
    //    {
    //        PieceView view = SpawnView(spawn.Piece, _layout.ToWorld(spawn.Piece.Coord.X, spawn.Position.Y));
    //        batch.Insert(0f, view.transform.DOMove(_layout.ToWorld(spawn.Piece.Coord), fallDuration).SetEase(Ease.OutQuad));
    //    }
    //}

    //private static bool IsDrop(IBoardStep s)
    //{
    //    return s is FallStep || (s is SpawnStep);
    //}

    private IEnumerator PlayStep(IBoardStep step)
    {
        if (step is SwapStep) return PlaySwap((SwapStep)step);
        //if (step is SpawnStep) return PlayPop((SpawnStep)step);
        if (step is ClearStep) return PlayClear((ClearStep)step);
        //if (s is DamageStep) return PlayDamage((DamageStep)s);
        //if (s is OverlayStep) return PlayOverlay((OverlayStep)s);
        //if (s is EffectStep) return PlayEffect((EffectStep)s);
        //if (s is ShuffleStep) return PlayShuffle((ShuffleStep)s);
        return Nothing();
    }

    private IEnumerator Nothing()
    {
        yield break;
    }

    private IEnumerator PlayClear(ClearStep step)
    {
        Sequence seq = DOTween.Sequence().SetId(this);
        var cleared = new List<BasePieceView>();

        foreach (Piece piece in step.Pieces)
        {
            if (!_views.TryGetValue(piece, out BasePieceView v)) continue;

            v.transform.DOKill();
            seq.Insert(0f, v.Disappear(clearDuration));
            cleared.Add(v);
        }

        if (cleared.Count == 0) { seq.Kill(); yield break; }

        yield return seq.WaitForCompletion();

        foreach (BasePieceView v in cleared) Release(v);
    }

    //private IEnumerator PlayPop(SpawnStep step)
    //{
    //    PieceView view = SpawnView(step.Piece, _layout.ToWorld(step.Piece.Coord));
    //    Tween tween = view.Appear(popDuration).SetId(this);
    //    yield return tween.WaitForCompletion();
    //}

    private IEnumerator PlaySwap(SwapStep step)
    {
        if (!_views.TryGetValue(step.PieceA, out BasePieceView a) || !_views.TryGetValue(step.PieceB, out BasePieceView b))
            yield break;

        Sequence seq = DOTween.Sequence().SetId(this);
        seq.Insert(0f, a.transform.DOMove(_layout.ToWorld(step.To), swapDuration).SetEase(Ease.OutQuad));
        seq.Insert(0f, b.transform.DOMove(_layout.ToWorld(step.From), swapDuration).SetEase(Ease.OutQuad));
        yield return seq.WaitForCompletion();
    }
}
