
using UnityEngine;

public class FloatingImage : MonoBehaviour
{
    [Header("Floating Settings")]
    [SerializeField] private float floatHeight = 15f;
    [SerializeField] private float floatSpeed = 1.5f;

    private RectTransform rectTransform;
    private Vector2 startPosition;

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();

        startPosition = rectTransform.anchoredPosition;
    }

    private void Update()
    {
        float newY = Mathf.Sin(Time.time * floatSpeed) * floatHeight;

        rectTransform.anchoredPosition = new Vector2(
            startPosition.x,
            startPosition.y + newY
        );
    }
}
