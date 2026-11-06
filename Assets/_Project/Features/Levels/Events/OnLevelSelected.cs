using Core.Events;

public struct OnLevelSelected
{
    public LevelData LevelData;

    public static void Trigger(LevelData levelData)
    {
        OnLevelSelected e = new OnLevelSelected();
        e.LevelData = levelData;

        EventBus.Publish(e);
    }
}