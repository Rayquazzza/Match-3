using Core.Events;
using UnityEngine;
using UnityEngine.EventSystems;

public sealed class PieceInput : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private Vector2 _firstTouchPosition;
    private Vector2 _lastTouchPosition;

    private BasePieceView _view;

    private void Awake()
    {
        _view = GetComponent<BasePieceView>();
    }
   
    public void OnPointerDown(PointerEventData eventData)
    {
        _firstTouchPosition = Camera.main.ScreenToWorldPoint(eventData.position);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _lastTouchPosition = Camera.main.ScreenToWorldPoint(eventData.position);
        CalculateDirection();
    }

    private void CalculateDirection()
    {
        float swipeThreshold = 0.5f;
        Vector2 delta = _lastTouchPosition - _firstTouchPosition;

        if (delta.magnitude > swipeThreshold)
        {
            Vector2Int direction = Vector2Int.zero;

            if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
            {
                direction = new Vector2Int(delta.x > 0 ? 1 : -1, 0);
            }
            else
            {
                direction = new Vector2Int(0, delta.y > 0 ? 1 : -1);
            }

            EventBus.Publish(new SwapRequested(_view.BasePiece, direction));

        }
    }
}
