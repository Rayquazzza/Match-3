using DG.Tweening;
using UnityEngine;

public class CandyPieceView : PieceView<CandyPiece>
{
    [SerializeField] private GameObject _disappearFxPrefab;

    public override Tween Disappear(float duration)
    {
        PlayFeedbacks();
        return base.Disappear(duration);
    }

    private void PlayFeedbacks()
    {
        if (_disappearFxPrefab != null)
            GameServiceLocator.Get<IPoolingService>().GetFromPool(_disappearFxPrefab, transform.position, Quaternion.identity);
    }
}