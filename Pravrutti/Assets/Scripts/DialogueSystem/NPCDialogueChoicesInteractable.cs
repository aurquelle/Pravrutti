using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DialogueSystem;

public class NPCDialogueChoicesInteractable : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerClickHandler
{
    [Header("References")]
    [SerializeField] private DialogueHolder dialogueHolder;

    [Header("Introduction Dialogue")]
    [SerializeField] private int introductionStartLine = 0;
    [SerializeField] private int introductionEndLine = 3;

    [Header("Returning Dialogue")]
    [SerializeField] private int returningStartLine;
    [SerializeField] private int returningEndLine;

    [Header("Dialogue Options Panel")]
    [SerializeField] private GameObject optionsPanel;

    [SerializeField] private Button option1Button;
    [SerializeField] private Button option2Button;
    [SerializeField] private Button option3Button;
    [SerializeField] private Button option4Button;

    [Header("Option 1 Dialogue")]
    [SerializeField] private int option1StartLine;
    [SerializeField] private int option1EndLine;

    [Header("Option 2 Dialogue")]
    [SerializeField] private int option2StartLine;
    [SerializeField] private int option2EndLine;

    [Header("Option 3 Dialogue")]
    [SerializeField] private int option3StartLine;
    [SerializeField] private int option3EndLine;

    [Header("First Meeting")]
    [SerializeField] private string firstMeetingKey = "NPCChoices_FirstMeeting";

    [Header("Hover Glow")]
    [SerializeField] private Image glowImage;
    [SerializeField] private float glowAlpha = 0.6f;
    [SerializeField] private float fadeDuration = 0.2f;

    private bool hasMetPlayer;
    private Coroutine glowCoroutine;

    private void Awake()
    {
                // Check whether the player has already met this NPC.
        hasMetPlayer = PlayerPrefs.GetInt(firstMeetingKey, 0) == 1;

        // Keep the options hidden until the NPC is interacted with.
        if (optionsPanel != null)
            optionsPanel.SetActive(false);

        if (glowImage != null)
        {
            Color color = glowImage.color;
            color.a = 0f;
            glowImage.color = color;
            glowImage.gameObject.SetActive(true);
        }

        // Connect each button to its corresponding dialogue.
        if (option1Button != null)
            option1Button.onClick.AddListener(PlayOption1);

        if (option2Button != null)
            option2Button.onClick.AddListener(PlayOption2);

        if (option3Button != null)
            option3Button.onClick.AddListener(PlayOption3);

    }

    private void OnDestroy()
    {
        if (option1Button != null)
            option1Button.onClick.RemoveListener(PlayOption1);

        if (option2Button != null)
            option2Button.onClick.RemoveListener(PlayOption2);

        if (option3Button != null)
            option3Button.onClick.RemoveListener(PlayOption3);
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
        if (dialogueHolder == null || dialogueHolder.IsPlaying)
            return;

        if (optionsPanel != null && optionsPanel.activeSelf)
            return;

        // FIRST INTERACTION: Introduction only.
        if (!hasMetPlayer)
        {
            dialogueHolder.StartKoHadiDialogue(
                introductionStartLine,
                introductionEndLine,
                OnIntroductionComplete
            );

            return;
        }

        // RETURNING INTERACTION: Play "Back again?"
        // Then show the four options.
        dialogueHolder.StartKoHadiDialogue(
            returningStartLine,
            returningEndLine,
            ShowOptions
        );
    }

    private void OnIntroductionComplete()
    {
        hasMetPlayer = true;

        PlayerPrefs.SetInt(firstMeetingKey, 1);
        PlayerPrefs.Save();

        // Do NOT show options here.
        // The player must interact with Ko Hadi again.
    }

    private void ShowOptions()
    {
        if (optionsPanel != null)
            optionsPanel.SetActive(true);
    }

    private void HideOptions()
    {
        if (optionsPanel != null)
            optionsPanel.SetActive(false);
    }

    private void PlayOption1()
    {
        PlaySelectedDialogue(option1StartLine, option1EndLine);
    }

    private void PlayOption2()
    {
        PlaySelectedDialogue(option2StartLine, option2EndLine);
    }

    private void PlayOption3()
    {
        PlaySelectedDialogue(option3StartLine, option3EndLine);
    }


    private void PlaySelectedDialogue(int startLine, int endLine)
    {
        if (dialogueHolder == null || dialogueHolder.IsPlaying)
            return;

        HideOptions();

        dialogueHolder.StartKoHadiDialogue(startLine, endLine);
    }

    private void FadeGlow(float targetAlpha)
    {
        if (glowImage == null)
            return;

        if (glowCoroutine != null)
            StopCoroutine(glowCoroutine);

        glowCoroutine = StartCoroutine(AnimateGlow(targetAlpha));
    }

    private System.Collections.IEnumerator AnimateGlow(float targetAlpha)
    {
        float startAlpha = glowImage.color.a;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            Color color = glowImage.color;
            color.a = Mathf.Lerp(startAlpha, targetAlpha, elapsed / fadeDuration);
            glowImage.color = color;

            yield return null;
        }

        Color finalColor = glowImage.color;
        finalColor.a = targetAlpha;
        glowImage.color = finalColor;

        glowCoroutine = null;
    }
}