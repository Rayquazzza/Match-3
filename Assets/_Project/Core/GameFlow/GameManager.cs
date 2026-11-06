using UnityEngine;

public class GameManager : MonoBehaviour, IGameManager  
{
    private ILevelService _levelService;

    private void Awake()
    {
        Initialization();
    }


    private void Initialization()
    {
        _levelService = new LevelService();

        if (GameServiceLocator.IsAvailable<IGameManager>())
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);

        GameServiceLocator.Register<IGameManager>(this, GameServiceLocator.ServiceLifecycle.Persistent);
    }
}
