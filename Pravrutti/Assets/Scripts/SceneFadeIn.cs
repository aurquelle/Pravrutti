using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SceneFadeIn : MonoBehaviour
{
    [Header("Fade Settings")]
    [SerializeField] private Image fadeOverlay;
    [SerializeField] private float fadeDuration = 1.5f;

    [Header("Background Music")]
    [SerializeField] private AudioSource prologueMusic;
    [SerializeField] private float targetVolume = 1f;

    private void Awake()
    {
        if (fadeOverlay != null)
        {
            Color color = fadeOverlay.color;
            color.a = 1f;
            fadeOverlay.color = color;
        }

        if (prologueMusic != null)
        {
            prologueMusic.volume = 0f;
            prologueMusic.playOnAwake = false;
        }
    }

    private void Start()
    {
        StartCoroutine(FadeIntoScene());
    }

    private IEnumerator FadeIntoScene()
    {
        if (prologueMusic != null)
            prologueMusic.Play();

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(elapsed / fadeDuration);

            // Fade screen from black to transparent.
            if (fadeOverlay != null)
            {
                Color color = fadeOverlay.color;
                color.a = Mathf.Lerp(1f, 0f, progress);
                fadeOverlay.color = color;
            }

            // Fade in Prologue music.
            if (prologueMusic != null)
            {
                prologueMusic.volume = Mathf.Lerp(
                    0f, targetVolume, progress
                );
            }

            yield return null;
        }

        if (fadeOverlay != null)
        {
            Color color = fadeOverlay.color;
            color.a = 0f;
            fadeOverlay.color = color;
        }

        if (prologueMusic != null)
            prologueMusic.volume = targetVolume;
    }
}
