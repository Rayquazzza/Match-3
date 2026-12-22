using Core.Events;
using UnityEngine;

public sealed class PopupSpawner : MonoBehaviour, IEventListener<PieceCleared>
{
    [SerializeField] private GameObject _popupPrefab;
    [SerializeField] private Transform _canvas;
    private IPoolingService _pool;
    private Camera _cam;

    private void Start()
    {
        _pool = GameServiceLocator.Get<IPoolingService>();
        _cam = Camera.main;
    }

    private void OnEnable() => this.EventStartListening<PieceCleared>();
    private void OnDisable() => this.EventStopListening<PieceCleared>();

    public void OnEvent(PieceCleared e)
    {
        if (e.ScoreValue <= 0 || _popupPrefab == null) return;

        Vector3 screenPos = _cam.WorldToScreenPoint(e.WorldPosition);

        GameObject go = _pool.GetFromPool(_popupPrefab, screenPos, Quaternion.identity);
        go.transform.SetParent(_canvas, false);
        go.transform.position = screenPos;

        if (go.TryGetComponent(out PopupScore popup))
            popup.Setup(e.ScoreValue, _pool);
    }
}