
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CGController : MonoBehaviour
{
    [Header("CG Settings")]
    [SerializeField] private Image cgImage;
    [SerializeField] private CanvasGroup cgCanvasGroup;

    [Header("Fade Settings")]
    [SerializeField] private float fadeDuration = 0.5f;

    private Coroutine currentTransition;

    private void Awake()
    {
        cgCanvasGroup.alpha = 0f;
        cgImage.enabled = false;
    }

    public void ShowCG(Sprite newCG)
    {
        if (newCG == null)
            return;

        if (currentTransition != null)
            StopCoroutine(currentTransition);

        currentTransition = StartCoroutine(ChangeCG(newCG));
    }

    public void HideCG()
    {
        if (currentTransition != null)
            StopCoroutine(currentTransition);

        currentTransition = StartCoroutine(FadeOut());
    }

    private IEnumerator ChangeCG(Sprite newCG)
    {
        // Fade out current CG first.
        if (cgImage.enabled)
        {
            yield return StartCoroutine(Fade(0f));
        }

        // Change image.
        cgImage.sprite = newCG;
        cgImage.enabled = true;

        // Fade in new CG.
        yield return StartCoroutine(Fade(1f));

        currentTransition = null;
    }

    private IEnumerator FadeOut()
    {
        yield return StartCoroutine(Fade(0f));

        cgImage.enabled = false;
        currentTransition = null;
    }

    private IEnumerator Fade(float targetAlpha)
    {
        float startAlpha = cgCanvasGroup.alpha;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            cgCanvasGroup.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                elapsed / fadeDuration
            );

            yield return null;
        }

        cgCanvasGroup.alpha = targetAlpha;
    }
}
