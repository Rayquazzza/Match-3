using UnityEngine;
using TMPro;
using DG.Tweening;

public sealed class PopupScore : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;

    public void Setup(int scoreValue, IPoolingService pool)
    {
        transform.DOKill();
        scoreText.DOKill();

        scoreText.text = $"+{scoreValue}";
        scoreText.alpha = 1f;
        transform.localScale = Vector3.one;

        transform.DOMoveY(transform.position.y + 60f, 0.6f);

        scoreText.DOFade(0, 0.6f).SetDelay(0.2f).OnComplete(() => 
        {
            PoolMember member = GetComponent<PoolMember>();
            if (member != null)
            {
                transform.SetParent(null);
                pool.ReturnToPool(member.myPrefab, gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        });
    }
}
