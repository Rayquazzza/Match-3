using DG.Tweening;
using UnityEngine;

public abstract class BasePieceView : MonoBehaviour
{
    [SerializeField] protected SpriteRenderer _spriteRenderer;

    public abstract Piece BasePiece { get; }
    protected Vector3 _baseScale = Vector3.one;
    protected float _initialAlpha = 1f;

    protected virtual void Awake()
    {
        _baseScale = transform.localScale;
        if (_spriteRenderer == null)
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (_spriteRenderer != null)
            _initialAlpha = _spriteRenderer.color.a;
    }

    public virtual void BindBase(Piece piece)
    {
        if (_spriteRenderer == null) return;

        Sprite icon = piece?.GetItemType()?.icon;
        if (icon != null)
            _spriteRenderer.sprite = icon;

        SetAlpha(_initialAlpha);
    }

    protected void SetAlpha(float alpha)
    {
        if (_spriteRenderer == null) return;
        Color c = _spriteRenderer.color;
        c.a = alpha;
        _spriteRenderer.color = c;
    }

    public virtual Tween Appear(float duration)
    {
        transform.localScale = Vector3.zero;
        return transform.DOScale(_baseScale, duration).SetEase(Ease.OutBack);
    }

    public virtual Tween Disappear(float duration)
    {
        return transform.DOScale(Vector3.zero, duration).SetEase(Ease.InBack);
    }

    private void OnDisable() => transform?.DOKill();
    private void OnDestroy() => transform?.DOKill();
}