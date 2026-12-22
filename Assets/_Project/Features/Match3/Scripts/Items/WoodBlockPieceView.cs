using DG.Tweening;
using UnityEngine;

public sealed class WoodBlockPieceView : PieceView<WoodBlockPiece>, IDamageableView
{
    [SerializeField] private float minAlpha = 0.35f;
    [SerializeField] private float shakeDuration = 0.2f;
    [SerializeField] private float shakeStrength = 0.1f;

    public Tween PlayDamage(int remainingHealth)
    {
        if (TypedPiece != null && TypedPiece.MaxHealth > 0)
        {
            float ratio = Mathf.Clamp01((float)remainingHealth / TypedPiece.MaxHealth);
            SetAlpha(Mathf.Lerp(minAlpha, _initialAlpha, ratio));
        }

        transform.DOKill(true);
        return transform.DOShakePosition(shakeDuration, shakeStrength);
    }
}