using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleMenu : MonoBehaviour
{
    public void StartGame()
    {
        // Replace "SampleScene" with the exact name of your gameplay scene
        SceneManager.LoadScene("MainForestScene");
    }
}
