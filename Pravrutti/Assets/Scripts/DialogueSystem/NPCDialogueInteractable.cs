using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DialogueSystem;

public class NPCDialogueInteractable : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerClickHandler
{
    [Header("Shared Dialogue")]
    [SerializeField] private DialogueHolder dialogueHolder;

    [SerializeField] private int startingLine = 0;
    [SerializeField] private int endingLine = 3;

    [Header("Hover Glow")]
    [SerializeField] private Image glowImage;
    [SerializeField] private float glowAlpha = 0.6f;
    [SerializeField] private float fadeDuration = 0.2f;

    private Coroutine glowCoroutine;

    private void Awake()
    {
        if (glowImage != null)
        {
            Color color = glowImage.color;
            color.a = 0f;
            glowImage.color = color;
            glowImage.gameObject.SetActive(true);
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
        if (dialogueHolder != null)
        {
            dialogueHolder.StartNPCDialogue(
                startingLine,
                endingLine
            );
        }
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
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            Color color = glowImage.color;

            color.a = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                elapsed / fadeDuration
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
