
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class EnemyHealthBar : MonoBehaviour
{
    [Header("Health Segments")]
    [SerializeField] private Image[] segments;

    [Header("Colors")]
    [SerializeField] private Color healthyColor = Color.green;
    [SerializeField] private Color damagedColor = Color.red;

    [Header("Fade Animation")]
    [SerializeField] private float fadeDuration = 0.6f;

    private CanvasGroup canvasGroup;
    private Coroutine fadeCoroutine;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
    }

    public void SetHealth(int currentHealth, int maxHealth)
    {
        if (segments == null || segments.Length == 0 || maxHealth <= 0)
            return;

        float healthLost = 1f -
            Mathf.Clamp01((float)currentHealth / maxHealth);

        int damagedSegments = Mathf.RoundToInt(
            healthLost * segments.Length
        );

        for (int i = 0; i < segments.Length; i++)
        {
            if (segments[i] == null)
                continue;

            segments[i].color =
                i < damagedSegments ? damagedColor : healthyColor;
        }
    }

    public void FadeIn()
    {
        gameObject.SetActive(true);

        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(Fade(0f, 1f));
    }

    private IEnumerator Fade(float startAlpha, float targetAlpha)
    {
        float elapsed = 0f;
        canvasGroup.alpha = startAlpha;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            canvasGroup.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                elapsed / fadeDuration
            );

            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
        fadeCoroutine = null;
    }

    public void Hide()
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        canvasGroup.alpha = 0f;
        gameObject.SetActive(false);
    }
}
