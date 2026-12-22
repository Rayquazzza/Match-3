using UnityEngine;

public sealed class GameManager : MonoBehaviour, IGameManager
{
    public LevelData SelectedLevel { get; private set; }

    private void Awake()
    {
        if (GameServiceLocator.IsAvailable<IGameManager>())
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
        GameServiceLocator.Register<IGameManager>(this, GameServiceLocator.ServiceLifecycle.Persistent);
    }

    public void SelectLevel(LevelData levelData)
    {
        SelectedLevel = levelData;
    }

    public void SaveLevelProgress(int levelID, int stars)
    {
        string key = $"Level_{levelID}_Stars";
        int currentBest = PlayerPrefs.GetInt(key, 0);

        if (stars > currentBest)
        {
            PlayerPrefs.SetInt(key, stars);
            PlayerPrefs.Save();
        }
    }
}