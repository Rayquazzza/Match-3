using Core.Events;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class ScoreHUD : MonoBehaviour, IEventListener<PieceCleared>, IEventListener<ScoreChanged>
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private float duration = 0.4f;

    private int _displayedScore = 0;
    private int _targetScore = 0;
    private Tween _scoreTween;

    private void Awake()
    {
        scoreText.text = "Score : 0";
    }

    private void OnEnable()
    {
        this.EventStartListening<PieceCleared>();
        this.EventStartListening<ScoreChanged>();
    }

    private void OnDisable()
    {
        this.EventStopListening<PieceCleared>();
        this.EventStopListening<ScoreChanged>();
        _scoreTween?.Kill();
    }

    public void OnEvent(PieceCleared e)
    {
        _targetScore += e.ScoreValue;
        AnimateToTarget();
    }

    public void OnEvent(ScoreChanged e)
    {
        if (e.Score == 0)
        {
            _displayedScore = 0;
            _targetScore = 0;
            _scoreTween?.Kill();
            scoreText.text = "Score : 0";
            return;
        }

        _targetScore = e.Score;
        AnimateToTarget();
    }

    private void AnimateToTarget()
    {
        _scoreTween?.Kill();
        _scoreTween = DOTween.To(() => _displayedScore, x => _displayedScore = x, _targetScore, duration)
            .SetEase(Ease.OutQuad)
            .OnUpdate(() => scoreText.text = $"Score : {_displayedScore}");
    }
}