using Core.Events;
using System;
using UnityEngine;

public class LevelService : ILevelService, IEventListener<OnLevelSelected>
{
    public LevelData CurrentLevelData { get; private set; }

    public event Action<LevelData> OnLoadLevelData;

    public LevelService()
    {
        this.EventStartListening();
        GameServiceLocator.Register<ILevelService>(this);
    }

    public void LoadLevelData(LevelData levelData)
    {
        CurrentLevelData = levelData;
    }

    public void LoadLevelData(LevelData levelData, E_GameState gameState)
    {
        CurrentLevelData = levelData;
        OnLoadLevelData?.Invoke(levelData);
    }

    public void SaveLevelProgress(int levelID, int starsEarned)
    {
        int currentSavedStars = PlayerPrefs.GetInt($"Level_{levelID}_Stars", 0);

        if (starsEarned > currentSavedStars)
        {
            PlayerPrefs.SetInt($"Level_{levelID}_Stars", starsEarned);
            PlayerPrefs.Save();
        }
    }

    public void ResetProgress()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }

    public void OnEvent(OnLevelSelected e)
    {
        CurrentLevelData = e.LevelData;
    }

    ~LevelService()
    {
        this.EventStopListening();
        GameServiceLocator.Unregister<ILevelService>();
    }
}
