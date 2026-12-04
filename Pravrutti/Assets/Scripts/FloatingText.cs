
using UnityEngine;

public class FloatingText : MonoBehaviour
{
    public float moveDistance = 10f;
    public float moveSpeed = 2f;

    private RectTransform rectTransform;
    private Vector2 startPosition;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        startPosition = rectTransform.anchoredPosition;
    }

    void Update()
    {
        float movement = Mathf.Sin(Time.time * moveSpeed) * moveDistance;

        rectTransform.anchoredPosition =
            startPosition + new Vector2(0, movement);
    }
}
