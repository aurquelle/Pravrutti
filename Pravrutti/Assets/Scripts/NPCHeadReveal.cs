
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class NPCHeadReveal : MonoBehaviour,
    IPointerClickHandler,
    IPointerEnterHandler,
    IPointerExitHandler
{
    [Header("Head Reference")]
    [SerializeField] private Image headImage;

    [Header("Glow Reference")]
    [SerializeField] private Image glowImage;
    [SerializeField] private float glowAlpha = 0.6f;
    [SerializeField] private float glowFadeDuration = 0.2f;

    [Header("Head Fade Settings")]
    [SerializeField] private float fadeDuration = 1f;

    private bool hasRevealed = false;

    private Coroutine glowCoroutine;

    private void Start()
    {
        // Hide the head initially.
        if (headImage != null)
        {
            Color color = headImage.color;
            color.a = 0f;
            headImage.color = color;
        }

        // Hide the glow initially.
        if (glowImage != null)
        {
            Color color = glowImage.color;
            color.a = 0f;
            glowImage.color = color;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        FadeGlow(glowAlpha);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        FadeGlow(0f);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (hasRevealed || headImage == null)
            return;

        hasRevealed = true;

        StartCoroutine(FadeInHead());
    }

    private IEnumerator FadeInHead()
    {
        float elapsedTime = 0f;

        Color color = headImage.color;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;

            color.a = Mathf.Lerp(
                0f,
                1f,
                elapsedTime / fadeDuration
            );

            headImage.color = color;

            yield return null;
        }

        color.a = 1f;
        headImage.color = color;
    }

    private void FadeGlow(float targetAlpha)
    {
        if (glowImage == null)
            return;

        if (glowCoroutine != null)
            StopCoroutine(glowCoroutine);

        glowCoroutine = StartCoroutine(
            AnimateGlow(targetAlpha)
        );
    }

    private IEnumerator AnimateGlow(float targetAlpha)
    {
        float startAlpha = glowImage.color.a;
        float elapsedTime = 0f;

        while (elapsedTime < glowFadeDuration)
        {
            elapsedTime += Time.deltaTime;

            Color color = glowImage.color;

            color.a = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                elapsedTime / glowFadeDuration
            );

            glowImage.color = color;

            yield return null;
        }

        Color finalColor = glowImage.color;
        finalColor.a = targetAlpha;
        glowImage.color = finalColor;

        glowCoroutine = null;
    }
}
