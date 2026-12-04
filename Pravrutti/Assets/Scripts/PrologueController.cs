
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using DialogueSystem;

public class PrologueController : MonoBehaviour
{
    [Header("Scene Transition")]
    public string sceneName;
    public DialogueHolder dialogueHolder;

    [SerializeField] private Image fadeImage;
    [SerializeField] private float fadeDuration = 1.5f;

    [Header("Background Music")]
    [SerializeField] private AudioSource backgroundMusic;

    private bool isTransitioning = false;
    private float startingVolume;

    private void Start()
    {
        // Initialize screen fade.
        if (fadeImage != null)
        {
            Color color = Color.black;
            color.a = 0f;
            fadeImage.color = color;
        }
        else
        {
            Debug.LogError("Fade Image is not assigned!");
        }

        // Remember the original music volume.
        if (backgroundMusic != null)
        {
            startingVolume = backgroundMusic.volume;
        }
    }

    void Update()
    {
        if (isTransitioning)
            return;

        if (!dialogueHolder.dialogueFinished)
            return;

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            StartCoroutine(FadeAndLoadScene());
        }
    }


    private IEnumerator FadeAndLoadScene()
    {
        isTransitioning = true;

        float elapsed = 0f;

        // Capture the current music volume when the fade begins.
        float musicStartVolume = backgroundMusic != null
            ? backgroundMusic.volume
            : 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(elapsed / fadeDuration);

            // Fade screen to black.
            if (fadeImage != null)
            {
                Color color = Color.black;
                color.a = progress;
                fadeImage.color = color;
            }

            // Fade music gradually.
            if (backgroundMusic != null && backgroundMusic.isPlaying)
            {
                backgroundMusic.volume = Mathf.Lerp(
                    musicStartVolume,
                    0f,
                    progress
                );
            }

            yield return null;
        }

        // Final screen fade.
        if (fadeImage != null)
        {
            Color color = Color.black;
            color.a = 1f;
            fadeImage.color = color;
        }

        // Stop music only after the fade has finished.
        if (backgroundMusic != null)
        {
            backgroundMusic.volume = 0f;
            backgroundMusic.Stop();
        }

        SceneManager.LoadScene(sceneName);
    }

}
