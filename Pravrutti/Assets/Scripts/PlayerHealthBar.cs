
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBar : MonoBehaviour
{
    [Header("Health Image")]
    [SerializeField] private Image healthFill;

    [Header("Smooth Health Animation")]
    [SerializeField] private float smoothSpeed = 5f;

    [Header("Fade Animation")]
    [SerializeField] private float fadeDuration = 0.6f;

    private CanvasGroup canvasGroup;

    private float targetFill = 1f;
    private float currentFill = 1f;
    private float fillVelocity;

    private Coroutine fadeCoroutine;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();

        canvasGroup.alpha = 0f;

        if (healthFill != null)
            healthFill.fillAmount = 1f;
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
}
