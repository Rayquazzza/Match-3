using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IGameManager 
{
    LevelData SelectedLevel { get; }

    void SaveLevelProgress(int levelID, int stars);
    void SelectLevel(LevelData data);
}
