using UnityEngine;
using Core.Tools;
using UnityEngine.SceneManagement;

public class StartUI : MonoBehaviour
{

    public void StartGame()
    {
        //SceneManager.LoadScene("LevelSelection");
        SingleSceneLoader.LoadScene("LevelSelection");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

}
