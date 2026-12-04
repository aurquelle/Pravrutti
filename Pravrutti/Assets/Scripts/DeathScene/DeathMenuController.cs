
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathMenuController : MonoBehaviour
{
    [Header("Scene Names")]
    [SerializeField] private string retrySceneName = "SampleScene";
    [SerializeField] private string mainMenuSceneName = "Main Menu";

    public void Retry()
    {
        SceneManager.LoadScene(retrySceneName);
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
