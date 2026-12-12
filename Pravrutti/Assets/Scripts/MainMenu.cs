
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Scene Transition")]
    [SerializeField] private string nextSceneName = "Prologue";
    [SerializeField] private Image fadeOverlay;
    [SerializeField] private float fadeDuration = 1.5f;

    [Header("Background Music")]
    [SerializeField] private AudioSource menuMusic;

    private bool isTransitioning = false;

    private void Start()
    {
        if (fadeOverlay != null)
        {
            fadeOverlay.gameObject.SetActive(true);

            Color color = fadeOverlay.color;
            color = Color.black;
            color.a = 0f;

            fadeOverlay.color = color;

            Debug.Log("FadeOverlay successfully initialized!");
        }
        else
        {
            Debug.LogError("FadeOverlay is NOT assigned!");
        }
    }

    public void PlayGame()
    {
        if (isTransitioning)
            return;

        // Reset tutorial for every new playthrough.
        PlayerPrefs.DeleteKey("HasSeenFirstBattleTutorial");
        PlayerPrefs.Save();

        Debug.Log("New playthrough started. Tutorial reset!");

        StartCoroutine(FadeAndLoadScene());
    }

    private IEnumerator FadeAndLoadScene()
    {
        isTransitioning = true;

        float elapsed = 0f;

        float startingVolume = menuMusic != null
            ? menuMusic.volume
            : 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(elapsed / fadeDuration);

            if (fadeOverlay != null)
            {
                Color color = Color.black;
                color.a = progress;
                fadeOverlay.color = color;
            }

            if (menuMusic != null)
            {
                menuMusic.volume = Mathf.Lerp(
                    startingVolume, 0f, progress
                );
            }

            yield return null;
        }

        if (fadeOverlay != null)
        {
            Color color = Color.black;
            color.a = 1f;
            fadeOverlay.color = color;
        }

        if (menuMusic != null)
            menuMusic.volume = 0f;
        PlayerPrefs.DeleteKey("ShrineNPC_FirstMeeting");
        PlayerPrefs.Save();
        SceneManager.LoadScene(nextSceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
