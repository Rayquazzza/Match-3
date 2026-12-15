using DG.Tweening;
using UnityEngine;

public abstract class BasePieceView : MonoBehaviour
{
    public abstract Piece BasePiece { get; }
    protected Vector3 _baseScale = Vector3.one;

    protected virtual void Awake()
    {
        _baseScale = transform.localScale;
    }

    public abstract void BindBase(Piece piece);

    public virtual Tween Appear(float duration)
    {
        transform.localScale = Vector3.zero;
        return transform.DOScale(_baseScale, duration).SetEase(Ease.OutBack);
    }

    public virtual Tween Disappear(float duration)
    {
        return transform.DOScale(Vector3.zero, duration).SetEase(Ease.InBack);
    }
}