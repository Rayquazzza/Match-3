using Core.Events;
using DG.Tweening;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public sealed class LevelProgressHUD : MonoBehaviour, IEventListener<LevelStarted>, IEventListener<PieceCleared>, IEventListener<ScoreChanged>
{
    [SerializeField] private Slider scoreBar;
    [SerializeField] private Image[] starIcons;

    private bool[] _starsUnlocked;
    private int _targetScore;
    private LevelGoals _goals;

    private void OnEnable()
    {
        this.EventStartListening<LevelStarted>();
        this.EventStartListening<PieceCleared>();
        this.EventStartListening<ScoreChanged>();
    }

    private void OnDisable()
    {
        this.EventStopListening<LevelStarted>();
        this.EventStopListening<PieceCleared>();
        this.EventStopListening<ScoreChanged>();
        scoreBar?.DOKill();
    }

    // Level Started Event
    public void OnEvent(LevelStarted e)
    {
        InitializeFromLevel(e.Data);
    }

    // PieceCleared Event
    public void OnEvent(PieceCleared e)
    {
        if (_goals == null) return;

        _targetScore += e.ScoreValue;
        UpdateScoreUI(_targetScore);
    }

    // ScoreChanged Event
    public void OnEvent(ScoreChanged e)
    {
        if (_goals == null) return;

        _targetScore = e.Score;

        if (e.Score == 0)
        {
            scoreBar.DOKill();
            scoreBar.value = 0;
        }

        UpdateScoreUI(_targetScore);
    }

    private void InitializeFromLevel(LevelData data)
    {
        if (data == null || data.goals == null) return;

        _goals = data.goals;
        _targetScore = 0;

        scoreBar.DOKill();
        scoreBar.maxValue = _goals.scoreToThirdStar;
        scoreBar.value = 0;

        starIcons = starIcons.OrderBy(s => s.rectTransform.anchoredPosition.x).ToArray();
        _starsUnlocked = new bool[starIcons.Length];

        float barWidth = scoreBar.GetComponent<RectTransform>().rect.width;
        int[] thresholds = { _goals.scoreToFirstStar, _goals.scoreToSecondStar, _goals.scoreToThirdStar };

        for (int i = 0; i < starIcons.Length; i++)
        {
            float ratio = (float)thresholds[i] / _goals.scoreToThirdStar;
            RectTransform starRect = starIcons[i].rectTransform;

            float newX = (ratio * barWidth) - (barWidth / 2f);
            starRect.anchoredPosition = new Vector2(newX, starRect.anchoredPosition.y);

            starIcons[i].color = Color.gray;
            starIcons[i].transform.localScale = Vector3.one;
        }
    }

    private void UpdateScoreUI(int newScore)
    {
        scoreBar.DOKill();
        scoreBar.DOValue(newScore, 0.5f);

        int starsEarned = _goals.GetStarsEarned(newScore);

        for (int i = 0; i < starIcons.Length; i++)
        {
            if (i < starsEarned && !_starsUnlocked[i])
            {
                _starsUnlocked[i] = true;
                starIcons[i].color = Color.white;
                starIcons[i].transform.DOKill(true);
                starIcons[i].transform.DOPunchScale(Vector3.one * 0.4f, 0.5f, 5, 0.5f);
            }
            else if (i < starsEarned)
            {
                starIcons[i].color = Color.white;
            }
            else
            {
                _starsUnlocked[i] = false;
                starIcons[i].color = Color.gray;
            }
        }
    }
}