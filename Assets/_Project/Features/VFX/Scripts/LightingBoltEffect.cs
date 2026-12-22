using UnityEngine;
using DG.Tweening;

[RequireComponent(typeof(PoolMember))]
public class LightingBoltEffect : MonoBehaviour
{
    private PoolMember _poolMember;
    private Tween _moveTween;
    private Tween _delayTween;

    private void Awake()
    {
        _poolMember = GetComponent<PoolMember>();
    }

    public void Setup(Vector3 targetPos, float duration)
    {
        KillTweens();

        _moveTween = transform
            .DOMove(targetPos, duration)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject, LinkBehaviour.KillOnDisable)
            .OnComplete(() =>
            {
                _delayTween = DOVirtual
                    .DelayedCall(0.1f, ReturnSafely)
                    .SetLink(gameObject, LinkBehaviour.KillOnDisable);
            });
    }

    private void ReturnSafely()
    {
        if (this == null || gameObject == null || !gameObject.activeInHierarchy)
            return;

        if (_poolMember != null && _poolMember.myPrefab != null)
        {
            _poolMember.ReturnToPool();
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    private void OnDisable()
    {
        KillTweens();
    }

    private void KillTweens()
    {
        _moveTween?.Kill();
        _moveTween = null;

        _delayTween?.Kill();
        _delayTween = null;
    }
}