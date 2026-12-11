
using System.Collections;
using UnityEngine;

public class EnemyHitEffect : MonoBehaviour
{
    [Header("Shake Settings")]
    [SerializeField] private float shakeDuration = 0.2f;
    [SerializeField] private float shakeMagnitude = 0.08f;

    [Header("Flash Settings")]
    [SerializeField] private Color hitFlashColor = Color.red;
    [Range(0f, 1f)]
    [SerializeField] private float flashStrength = 0.75f;
    [SerializeField] private float flashDuration = 0.2f;

    private Transform shakeTarget;
    private Vector3 originalPosition;

    private SpriteRenderer targetSprite;
    private SpriteRenderer overlayRenderer;

    private Coroutine hitCoroutine;

    // Automatically find the current enemy's sprite.
    public void SetTarget(GameObject enemy)
    {
        if (enemy == null)
            return;

        if (overlayRenderer != null)
            Destroy(overlayRenderer.gameObject);

        if (hitCoroutine != null)
            StopCoroutine(hitCoroutine);

        // Reset previous enemy's position.
        if (shakeTarget != null)
            shakeTarget.localPosition = originalPosition;

        shakeTarget = enemy.transform;
        originalPosition = shakeTarget.localPosition;

        targetSprite = enemy.GetComponentInChildren<SpriteRenderer>();

        if (targetSprite == null)
        {
            Debug.LogWarning("No SpriteRenderer found on " + enemy.name);
            return;
        }

        // Create flash overlay automatically.
        GameObject overlay = new GameObject("HitFlashOverlay");

        overlay.transform.SetParent(targetSprite.transform, false);
        overlay.transform.localPosition = Vector3.zero;
        overlay.transform.localRotation = Quaternion.identity;
        overlay.transform.localScale = Vector3.one;

        overlayRenderer = overlay.AddComponent<SpriteRenderer>();

        overlayRenderer.enabled = false;
        overlayRenderer.sortingLayerID = targetSprite.sortingLayerID;
        overlayRenderer.sortingOrder = targetSprite.sortingOrder + 1;
    }

    private void LateUpdate()
    {
        if (targetSprite == null || overlayRenderer == null)
            return;

        // Follow animated sprite frames.
        overlayRenderer.sprite = targetSprite.sprite;
        overlayRenderer.flipX = targetSprite.flipX;
        overlayRenderer.flipY = targetSprite.flipY;
        overlayRenderer.drawMode = targetSprite.drawMode;
        overlayRenderer.size = targetSprite.size;
        overlayRenderer.sortingLayerID = targetSprite.sortingLayerID;
        overlayRenderer.sortingOrder = targetSprite.sortingOrder + 1;
        overlayRenderer.maskInteraction = targetSprite.maskInteraction;
    }

    public void PlayHitEffect()
    {
        if (shakeTarget == null || targetSprite == null)
            return;

        if (hitCoroutine != null)
            StopCoroutine(hitCoroutine);

        shakeTarget.localPosition = originalPosition;

        hitCoroutine = StartCoroutine(HitRoutine());
    }

    private IEnumerator HitRoutine()
    {
        float duration = Mathf.Max(shakeDuration, flashDuration);
        float elapsed = 0f;

        overlayRenderer.enabled = true;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            // Shake.
            if (elapsed < shakeDuration)
            {
                float x = Random.Range(-1f, 1f) * shakeMagnitude;
                float y = Random.Range(-1f, 1f) * shakeMagnitude;

                shakeTarget.localPosition =
                    originalPosition + new Vector3(x, y, 0f);
            }
            else
            {
                shakeTarget.localPosition = originalPosition;
            }

            // Flash.
            if (elapsed < flashDuration)
            {
                float progress = elapsed / flashDuration;

                float alpha =
                    Mathf.Sin(progress * Mathf.PI) * flashStrength;

                Color color = hitFlashColor;
                color.a = alpha;

                overlayRenderer.color = color;
            }

            yield return null;
        }

        shakeTarget.localPosition = originalPosition;
        overlayRenderer.enabled = false;

        hitCoroutine = null;
    }

    private void OnDisable()
    {
        if (hitCoroutine != null)
            StopCoroutine(hitCoroutine);

        if (shakeTarget != null)
            shakeTarget.localPosition = originalPosition;

        if (overlayRenderer != null)
            overlayRenderer.enabled = false;
    }
}
