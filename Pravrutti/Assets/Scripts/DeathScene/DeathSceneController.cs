
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DeathSceneController : MonoBehaviour
{
    [Header("Fade Transition")]
    [SerializeField] private Image fadeOverlay;
    [SerializeField] private float fadeDuration = 0.8f;

    [Header("Handprints")]
    [SerializeField] private Image[] handprints;
    [SerializeField] private float delayBetweenHandprints = 0.4f;
    [SerializeField] private float slamDuration = 0.25f;
    [SerializeField] private float impactScale = 1.3f;
    [SerializeField] private float dropDistance = 150f;

    private Vector3[] originalScales;
    private Vector2[] originalPositions;

    [Header("Screen Shake")]
    [SerializeField] private RectTransform screenContainer;
    [SerializeField] private float shakeDuration = 0.15f;
    [SerializeField] private float shakeStrength = 15f;

    private Vector2 originalScreenPosition;

    [Header("Audio")]
    [SerializeField] private AudioSource deathAudio;
    [SerializeField] private AudioSource impactAudio;

    [Header("Scene Transition")]
    [SerializeField] private string nextSceneName = "DeathMenu";
    [SerializeField] private float transitionDelay = 1.5f;

    private void Start()
    {
        originalScales = new Vector3[handprints.Length];
        originalPositions = new Vector2[handprints.Length];

        for (int i = 0; i < handprints.Length; i++)
        {
            if (handprints[i] == null)
                continue;

            RectTransform rect = handprints[i].rectTransform;

            originalScales[i] = rect.localScale;
            originalPositions[i] = rect.anchoredPosition;

            Color color = handprints[i].color;
            color.a = 0f;
            handprints[i].color = color;
        }

        if (screenContainer != null)
            originalScreenPosition = screenContainer.anchoredPosition;

        StartCoroutine(PlayDeathSequence());
    }

    private IEnumerator PlayDeathSequence()
    {
        if (deathAudio != null)
            deathAudio.Play();

        for (int i = 0; i < handprints.Length; i++)
        {
            if (handprints[i] == null)
                continue;

            yield return StartCoroutine(SlamHandprint(i));

            if (screenContainer != null)
                StartCoroutine(ScreenShake());

            if (impactAudio != null)
                impactAudio.Play();

            yield return new WaitForSeconds(delayBetweenHandprints);
        }

        // Wait after the final handprint appears.
        yield return new WaitForSeconds(transitionDelay);

        // Fade the screen to black.
        yield return StartCoroutine(FadeToBlack());

        // Load the next scene.
        SceneManager.LoadScene(nextSceneName);
    }

    private IEnumerator SlamHandprint(int index)
    {
        Image handprint = handprints[index];
        RectTransform rect = handprint.rectTransform;

        Vector2 finalPosition = originalPositions[index];
        Vector3 finalScale = originalScales[index];

        Vector2 startPosition =
            finalPosition + Vector2.up * dropDistance;

        rect.anchoredPosition = startPosition;
        rect.localScale = finalScale * 0.85f;

        Color color = handprint.color;
        color.a = 1f;
        handprint.color = color;

        float elapsed = 0f;

        while (elapsed < slamDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / slamDuration);
            float easedProgress = progress * progress;

            rect.anchoredPosition = Vector2.Lerp(
                startPosition,
                finalPosition,
                easedProgress
            );

            rect.localScale = Vector3.Lerp(
                finalScale * 0.85f,
                finalScale * impactScale,
                easedProgress
            );

            yield return null;
        }

        float bounceDuration = 0.12f;
        elapsed = 0f;

        while (elapsed < bounceDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / bounceDuration);

            rect.localScale = Vector3.Lerp(
                finalScale * impactScale,
                finalScale,
                progress
            );

            yield return null;
        }

        rect.anchoredPosition = finalPosition;
        rect.localScale = finalScale;
    }

    private IEnumerator ScreenShake()
    {
        if (screenContainer == null)
            yield break;

        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            elapsed += Time.deltaTime;

            Vector2 randomOffset =
                UnityEngine.Random.insideUnitCircle * shakeStrength;

            screenContainer.anchoredPosition =
                originalScreenPosition + randomOffset;

            yield return null;
        }

        screenContainer.anchoredPosition = originalScreenPosition;
    }

    private IEnumerator FadeToBlack()
    {
        if (fadeOverlay == null)
            yield break;

        float elapsed = 0f;

        Color color = fadeOverlay.color;
        color.a = 0f;
        fadeOverlay.color = color;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            color.a = Mathf.Lerp(
                0f,
                1f,
                elapsed / fadeDuration
            );

            fadeOverlay.color = color;

            yield return null;
        }

        color.a = 1f;
        fadeOverlay.color = color;
    }
}
