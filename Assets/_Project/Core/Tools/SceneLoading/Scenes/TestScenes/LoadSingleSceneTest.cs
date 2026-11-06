using Core.Tools;
using UnityEngine;

public class LoadSingleSceneTest : MonoBehaviour
{
    

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            SingleSceneLoader.LoadScene("TestScene","SingleLoadingScene");
        }
    }
}
