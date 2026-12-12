
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DialogueSystem;

public class NPCDialogueInteractable : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerClickHandler
{
    [Header("References")]
    [SerializeField] private DialogueHolder dialogueHolder;
    [SerializeField] private InventoryManager inventoryManager;

    [Header("First Meeting Dialogue")]
    [SerializeField] private int firstMeetingStartLine = 0;
    [SerializeField] private int firstMeetingEndLine = 3;

    [Header("Reminder Dialogue")]
    [SerializeField] private int reminderLineIndex = 3;

    [Header("Final Dialogue")]
    [SerializeField] private int finalDialogueStartLine = 4;
    [SerializeField] private int finalDialogueEndLine = 7;

    [Header("Completion")]
    [SerializeField] private int requiredItemCount = 6;
    [SerializeField] private string epilogueSceneName = "Epilogue";

    [SerializeField] private string firstMeetingKey = "ShrineNPC_FirstMeeting";

    [Header("Hover Glow")]
    [SerializeField] private Image glowImage;
    [SerializeField] private float glowAlpha = 0.6f;
    [SerializeField] private float fadeDuration = 0.2f;

    private Coroutine glowCoroutine;

    private bool hasMetPlayer;

    private void MarkFirstMeetingComplete()
    {
        hasMetPlayer = true;

        PlayerPrefs.SetInt(firstMeetingKey, 1);
        PlayerPrefs.Save();
    }
    private void Awake()
    {
        hasMetPlayer = PlayerPrefs.GetInt(firstMeetingKey, 0) == 1;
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
        if (dialogueHolder == null || inventoryManager == null)
            return;

        if (dialogueHolder.IsPlaying)
            return;

        int collectedItems = inventoryManager.GetCollectedItemCount();
        int remainingItems = Mathf.Max(0, requiredItemCount - collectedItems);

        // STATE 3: All six items collected.
        if (remainingItems == 0)
        {
            dialogueHolder.StartNPCDialogue(
                finalDialogueStartLine,
                finalDialogueEndLine,
                LoadEpilogue
            );

            return;
        }

        // STATE 1: First meeting.
        if (!hasMetPlayer)
        {
            dialogueHolder.StartNPCDialogue(
                firstMeetingStartLine,
                firstMeetingEndLine,
                MarkFirstMeetingComplete
            );

            return;
        }

        // STATE 2: Returning without all six items.
        string reminderMessage =
            $"Looks like you still need {remainingItems} items.";

        dialogueHolder.StartNPCDialogueWithMessage(
            reminderLineIndex,
            reminderMessage
        );
    }

    private void LoadEpilogue()
    {
        SceneManager.LoadScene(epilogueSceneName);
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
