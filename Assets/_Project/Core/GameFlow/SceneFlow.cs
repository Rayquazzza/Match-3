using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneFlow : MonoBehaviour
{
    [SerializeField] private string _bootstrapScene = "Bootstrap";
    [SerializeField] private string _titleScreen = "StartScreen";

    private void Start()
    {
        if (SceneManager.GetActiveScene().name == _bootstrapScene) SceneManager.LoadScene(_titleScreen);
    }
}
