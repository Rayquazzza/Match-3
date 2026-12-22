using DG.Tweening;
using UnityEngine;

public class OverlayPieceView : PieceView<OverlayPiece>, IDamageableView
{
    [SerializeField] private GameObject _breakFxPrefab;
    [SerializeField] private float _minAlpha = 0.4f;
    [SerializeField] private float _shakeDuration = 0.2f;
    [SerializeField] private float _shakeStrength = 0.1f;

    public Tween PlayDamage(int remainingHealth)
    {
        if (TypedPiece != null && TypedPiece.MaxHealth > 0)
        {
            float ratio = Mathf.Clamp01((float)remainingHealth / TypedPiece.MaxHealth);
            SetAlpha(Mathf.Lerp(_minAlpha, _initialAlpha, ratio));
        }

        transform.DOKill(true);
        return transform.DOShakePosition(_shakeDuration, _shakeStrength);
    }

    public override Tween Disappear(float duration)
    {
        if (_breakFxPrefab != null)
            GameServiceLocator.Get<IPoolingService>().GetFromPool(_breakFxPrefab, transform.position, Quaternion.identity);

        return base.Disappear(duration);
    }
}