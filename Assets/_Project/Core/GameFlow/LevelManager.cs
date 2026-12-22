using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public sealed class LevelManager : MonoBehaviour
{
    [SerializeField] private LevelData _data;
    [SerializeField] private BoardPresenter _presenter;
    [SerializeField] private float _spacing;
    [SerializeField] private List<MatchPattern> _patterns;

    [Space(5)]
    [Header("Background")]
    [SerializeField] private BoardBackgroundView _background;


    private GameSession _session;

    private void Start()
    {
        LevelData levelToPlay = _data;

        if (GameServiceLocator.IsAvailable<IGameManager>())
        {
            LevelData selected = GameServiceLocator.Get<IGameManager>().SelectedLevel;
            if (selected != null) levelToPlay = selected;
        }

        _data = levelToPlay;
        Build(_data);
        _session.OutOfMoves += OnMovesDepleted;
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

        BoardEngine engine = new BoardEngine(board,data, _patterns);

        BoardLayout layout = new BoardLayout(data.width, data.height, _spacing);

        _background.Build(board, layout);
        _presenter.Show(board, data, layout);


        _session = new GameSession(engine, data);
        _session.Begin();
    }

    private void OnMovesDepleted()
    {
        int stars = _data.goals.GetStarsEarned(_session.Score);

        if (GameServiceLocator.IsAvailable<IGameManager>())
            GameServiceLocator.Get<IGameManager>().SaveLevelProgress(_data.levelID, stars);
    }

    private void OnDestroy()
    {
        if (_session != null)
        {
            _session.OutOfMoves -= OnMovesDepleted;
            _session.Stop();
        }
    }
}
