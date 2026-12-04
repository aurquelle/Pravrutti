
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class PlayerHealthBar : MonoBehaviour
{
    [Header("Health Image")]
    [SerializeField] private Image healthFill;

    [Header("Smooth Health Animation")]
    [SerializeField] private float smoothSpeed = 2f;

    [Header("Fade Animation")]
    [SerializeField] private float fadeDuration = 0.6f;

    [Header("Shake Animation")]
    [SerializeField] private float shakeIntensity = 5f;
    [SerializeField] private float shakeDuration = 0.15f;

    private CanvasGroup canvasGroup;
    private RectTransform rectTransform;

    private Vector2 originalPosition;

    private float targetFill = 1f;
    private float currentFill = 1f;

    private Coroutine fadeCoroutine;
    private Coroutine shakeCoroutine;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        rectTransform = GetComponent<RectTransform>();

        originalPosition = rectTransform.anchoredPosition;

        canvasGroup.alpha = 0f;

        if (healthFill != null)
        {
            currentFill = healthFill.fillAmount;
            targetFill = currentFill;
        }
    }

    private void Update()
    {
        if (healthFill == null)
            return;

        currentFill = Mathf.MoveTowards(
            currentFill,
            targetFill,
            smoothSpeed * Time.deltaTime
        );

        healthFill.fillAmount = currentFill;
    }

    public void SetHealth(int currentHealth, int maxHealth)
    {
        if (maxHealth <= 0)
            return;

        targetFill = Mathf.Clamp01(
            (float)currentHealth / maxHealth
        );

        Debug.Log("Player health bar target: " + targetFill);

        // Restart the shake from its original position.
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            rectTransform.anchoredPosition = originalPosition;
        }

        shakeCoroutine = StartCoroutine(Shake());
    }

    public void FadeIn()
    {
        gameObject.SetActive(true);

        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(Fade(1f));
    }

    public void FadeOut()
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(Fade(0f));
    }

    private IEnumerator Fade(float targetAlpha)
    {
        float startAlpha = canvasGroup.alpha;
        float elapsed = 0f;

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

        if (targetAlpha == 0f)
            gameObject.SetActive(false);
    }

    private IEnumerator Shake()
    {
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            Vector2 offset = Random.insideUnitCircle * shakeIntensity;

            rectTransform.anchoredPosition =
                originalPosition + offset;

            elapsed += Time.deltaTime;

            yield return null;
        }

        rectTransform.anchoredPosition = originalPosition;
        shakeCoroutine = null;
    }

    private void OnDisable()
    {
        if (rectTransform != null)
            rectTransform.anchoredPosition = originalPosition;

        shakeCoroutine = null;
    }
}
