
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BlipFadeOut : MonoBehaviour
{
    [SerializeField] private float fadeDuration = 0.5f;

    private SpriteRenderer[] spriteRenderers;
    private Graphic[] uiGraphics;

    private bool isFading;

    private void Awake()
    {
        spriteRenderers =
            GetComponentsInChildren<SpriteRenderer>(true);

        uiGraphics =
            GetComponentsInChildren<Graphic>(true);
    }

    public void FadeOut()
    {
        if (isFading)
            return;

        isFading = true;
        StartCoroutine(FadeRoutine());
    }

    private IEnumerator FadeRoutine()
    {
        Color[] spriteColors = new Color[spriteRenderers.Length];
        Color[] uiColors = new Color[uiGraphics.Length];

        for (int i = 0; i < spriteRenderers.Length; i++)
            spriteColors[i] = spriteRenderers[i].color;

        for (int i = 0; i < uiGraphics.Length; i++)
            uiColors[i] = uiGraphics[i].color;

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            float alpha = 1f - Mathf.Clamp01(elapsed / fadeDuration);

            for (int i = 0; i < spriteRenderers.Length; i++)
            {
                if (spriteRenderers[i] == null) continue;

                Color color = spriteColors[i];
                color.a *= alpha;

                spriteRenderers[i].color = color;
            }

            for (int i = 0; i < uiGraphics.Length; i++)
            {
                if (uiGraphics[i] == null) continue;

                Color color = uiColors[i];
                color.a *= alpha;

                uiGraphics[i].color = color;
            }

            yield return null;
        }

        Destroy(gameObject);
    }
}
