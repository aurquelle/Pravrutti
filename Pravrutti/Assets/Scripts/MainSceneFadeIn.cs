
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MainSceneFadeIn : MonoBehaviour
{
    [Header("Screen Fade")]
    [SerializeField] private Image fadeImage;
    [SerializeField] private float fadeDuration = 1.5f;

    [Header("Background Music")]
    [SerializeField] private AudioSource backgroundMusic;

    private float targetMusicVolume;

    private void Start()
    {
        // Initialize screen as completely black.
        if (fadeImage != null)
        {
            fadeImage.gameObject.SetActive(true);

            Color color = Color.black;
            color.a = 1f;
            fadeImage.color = color;
        }

        // Remember the intended music volume.
        if (backgroundMusic != null)
        {
            targetMusicVolume = backgroundMusic.volume;

            // Start music silently.
            backgroundMusic.volume = 0f;

            if (!backgroundMusic.isPlaying)
            {
                backgroundMusic.Play();
            }
        }

        StartCoroutine(FadeInScene());
    }

    private IEnumerator FadeInScene()
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsed / fadeDuration
            );

            // Fade screen from black to transparent.
            if (fadeImage != null)
            {
                Color color = Color.black;
                color.a = 1f - progress;
                fadeImage.color = color;
            }

            // Fade music in.
            if (backgroundMusic != null)
            {
                backgroundMusic.volume = Mathf.Lerp(
                    0f,
                    targetMusicVolume,
                    progress
                );
            }

            yield return null;
        }

        // Ensure final values are correct.
        if (fadeImage != null)
        {
            Color color = Color.black;
            color.a = 0f;
            fadeImage.color = color;
        }

        if (backgroundMusic != null)
        {
            backgroundMusic.volume = targetMusicVolume;
        }
    }
}
