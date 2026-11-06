using UnityEngine;

public class LevelManager : MonoBehaviour
{
    private IScoreService _scoreService;

    private IMoveService _moveService;

    private IMatchService _matchService;

    private void Awake()
    {
        RegisterServices();
    }

    private void RegisterServices()
    {
        _scoreService = new ScoreService();
        _moveService = new MoveService();
        _matchService = new MatchService(); 
    }

    private void Start()
    {
        GameServiceLocator.Get<IMoveService>().OnOutOfMoves += OnMovesDepleted;
    }

    private void OnMovesDepleted()
    {
        ILevelService levelService = GameServiceLocator.Get<ILevelService>();
        int finalScore = _scoreService.Score;
        LevelData currentLevel = levelService.CurrentLevelData;

        int stars = currentLevel.goals.GetStarsEarned(finalScore);

        levelService.SaveLevelProgress(currentLevel.levelID, stars);

    }

    private void OnDestroy()
    {
        if (_moveService != null)
            _moveService.OnOutOfMoves -= OnMovesDepleted;
    }
}
