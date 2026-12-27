using UnityEngine;
using UnityEngine.SceneManagement;

public class ClearClick : MonoBehaviour
{
    public string gameSceneName = "SampleScene";

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            SceneManager.LoadScene(gameSceneName);
        }
    }
}