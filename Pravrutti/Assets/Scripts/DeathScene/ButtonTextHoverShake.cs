
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class ButtonTextHoverShake : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler
{
    [Header("Text Reference")]
    [SerializeField] private TMP_Text buttonText;

    [Header("Shake Settings")]
    [SerializeField] private float shakeAmount = 2f;
    [SerializeField] private float shakeSpeed = 0.04f;

    private RectTransform textRect;
    private Vector2 originalPosition;
    private Coroutine shakeCoroutine;

    private void Awake()
    {
        if (buttonText == null)
            buttonText = GetComponent<TMP_Text>();

        textRect = buttonText.rectTransform;
        originalPosition = textRect.anchoredPosition;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (shakeCoroutine == null)
            shakeCoroutine = StartCoroutine(ShakeText());
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        StopShaking();
    }

    private IEnumerator ShakeText()
    {
        while (true)
        {
            Vector2 randomOffset = Random.insideUnitCircle * shakeAmount;

            textRect.anchoredPosition =
                originalPosition + randomOffset;

            yield return new WaitForSeconds(shakeSpeed);
        }
    }

    private void StopShaking()
    {
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            shakeCoroutine = null;
        }

        textRect.anchoredPosition = originalPosition;
    }

    private void OnDisable()
    {
        StopShaking();
    }
}
