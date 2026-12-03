using UnityEngine;

public class UILineBoil : MonoBehaviour
{
    [Header("Line Boil Settings")]
    [SerializeField] private float wobbleSpeed = 8f;
    [SerializeField] private float positionStrength = 1.5f;
    [SerializeField] private float rotationStrength = 0.5f;
    [SerializeField] private float scaleStrength = 0.005f;

    private RectTransform rectTransform;

    private Vector2 originalPosition;
    private Quaternion originalRotation;
    private Vector3 originalScale;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        originalPosition = rectTransform.anchoredPosition;
        originalRotation = rectTransform.localRotation;
        originalScale = rectTransform.localScale;
    }

    private void Update()
    {
        float time = Time.unscaledTime * wobbleSpeed;

        float noiseX = Mathf.PerlinNoise(time, 0f) - 0.5f;
        float noiseY = Mathf.PerlinNoise(0f, time) - 0.5f;
        float noiseRotation = Mathf.PerlinNoise(time, time) - 0.5f;

        rectTransform.anchoredPosition = originalPosition +
            new Vector2(noiseX, noiseY) * positionStrength;

        rectTransform.localRotation = originalRotation *
            Quaternion.Euler(0f, 0f, noiseRotation * rotationStrength);

        float scale = 1f + noiseY * scaleStrength;

        rectTransform.localScale = Vector3.Scale(
            originalScale,
            new Vector3(scale, scale, 1f)
        );
    }

    private void OnDisable()
    {
        if (rectTransform == null) return;

        rectTransform.anchoredPosition = originalPosition;
        rectTransform.localRotation = originalRotation;
        rectTransform.localScale = originalScale;
    }
}

