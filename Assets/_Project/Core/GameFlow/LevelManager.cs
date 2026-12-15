using UnityEngine;
using UnityEngine.UIElements;

public sealed class LevelManager : MonoBehaviour
{
    [SerializeField] private LevelData _data;
    [SerializeField] private BoardPresenter _presenter;
    [SerializeField] private float spacing;

    [Space(5)]
    [Header("Background")]
    [SerializeField] private BoardBackgroundView _background;

    private IScoreService _scoreService;

    private IMoveService _moveService;

    private IMatchService _matchService;

    private GameFlow _flow;
   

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
        Build(_data);
    }

    private void Build(LevelData data)
    {
        if (data.width <= 0 || data.height <= 0)
        {
            Debug.LogWarning("[LevelManager] Taille de grille invalide, génération annulée.");
            return;
        }

        bool[,] activeCells = new bool[data.width, data.height];
        for (int i = 0; i < data.grid.Length; i++)
        {
            int x = i % data.width;
            int y = i / data.width;
            activeCells[x, y] = data.grid[i].isValid;
        }

        Board board = new Board(data.width, data.height, activeCells );

        BoardEngine engine = new BoardEngine(board,data);

        BoardLayout layout = new BoardLayout(data.width, data.height, spacing);

        _background.Build(board, layout);
        _presenter.Show(board, data, layout);


        _flow = new GameFlow(engine, data);
        _flow.Begin();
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

        _flow.Stop();
    }
}
