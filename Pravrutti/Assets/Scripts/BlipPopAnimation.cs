
using System.Collections;
using UnityEngine;

public class BlipPopAnimation : MonoBehaviour
{
    [Header("Pop Animation Settings")]
    [SerializeField] private float popScale = 1.4f;
    [SerializeField] private float popDuration = 0.08f;
    [SerializeField] private float shrinkDuration = 0.12f;

    private Vector3 originalScale;
    private bool isAnimating = false;

    private void Awake()
    {
        originalScale = transform.localScale;
    }

    public void PlayPop()
    {
        if (isAnimating)
            return;

        StartCoroutine(PopRoutine());
    }

    private IEnumerator PopRoutine()
    {
        isAnimating = true;

        // Grow slightly bigger.
        Vector3 bigScale = originalScale * popScale;

        float elapsed = 0f;

        while (elapsed < popDuration)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / popDuration;

            transform.localScale = Vector3.Lerp(
                originalScale,
                bigScale,
                t
            );

            yield return null;
        }

        // Shrink down to nothing.
        elapsed = 0f;

        while (elapsed < shrinkDuration)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / shrinkDuration;

            transform.localScale = Vector3.Lerp(
                bigScale,
                Vector3.zero,
                t
            );

            yield return null;
        }

        transform.localScale = Vector3.zero;

        // Remove the blip after animation.
        Destroy(gameObject);
    }
}
