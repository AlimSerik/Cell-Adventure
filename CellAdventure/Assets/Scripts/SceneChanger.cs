using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    public string loadScene;

    public void ChangeScene()
    {
        SceneManager.LoadScene(loadScene);
    }
}
