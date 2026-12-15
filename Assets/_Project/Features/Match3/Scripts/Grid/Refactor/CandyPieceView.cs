using UnityEngine;
using DG.Tweening;
using System;

public class CandyPieceView : PieceView<CandyPiece>
{
    [SerializeField] private SpriteRenderer _spriteRenderer;

    [SerializeField] private GameObject _DisappearFxPrefab;

    public override void Bind(CandyPiece piece)
    {
        base.Bind(piece);
        _spriteRenderer.sprite = piece.GetItemType().icon;
    }

    public override Tween Disappear(float duration)
    {
        PlayFeedbacks();
        return base.Disappear(duration);     
    }

    private void PlayFeedbacks()
    {
       GameServiceLocator.Get<IPoolingService>().GetFromPool(_DisappearFxPrefab,transform.position, Quaternion.identity);
      
    }
}