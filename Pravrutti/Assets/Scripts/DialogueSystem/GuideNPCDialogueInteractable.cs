
using DialogueSystem;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GuideNPCDialogueInteractable : MonoBehaviour,
    IPointerClickHandler,
    IPointerEnterHandler,
    IPointerExitHandler
{
    [Header("References")]
    [SerializeField] private DialogueHolder dialogueHolder;

    [Header("Dialogue Choices UI")]
    [SerializeField] private GameObject choicesPanel;
    [SerializeField] private Button[] choiceButtons;
    [SerializeField] private Text[] choiceLabels;

    [Header("Dialogue Lines")]
    [SerializeField] private int greetingStartLine = 0;
    [SerializeField] private int greetingEndLine = 2;

    [Header("Radar Tutorial")]
    [SerializeField] private int radarStartLine = 3;
    [SerializeField] private int radarEndLine = 5;

    [Header("Enemy Tutorial")]
    [SerializeField] private int enemyStartLine = 6;
    [SerializeField] private int enemyEndLine = 8;

    [Header("Environment Hints")]
    [SerializeField] private int hintsStartLine = 9;
    [SerializeField] private int hintsEndLine = 11;

    private bool isInteracting = false;

    private void Awake()
    {
        if (choicesPanel != null)
            choicesPanel.SetActive(false);

        // Connect the buttons to their respective options.
        for (int i = 0; i < choiceButtons.Length; i++)
        {
            int buttonIndex = i;

            if (choiceButtons[i] != null)
            {
                choiceButtons[i].onClick.AddListener(
                    () => SelectOption(buttonIndex)
                );
            }
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (dialogueHolder == null)
            return;

        if (dialogueHolder.IsPlaying || isInteracting)
            return;

        StartGuideDialogue();
    }

    private void StartGuideDialogue()
    {
        isInteracting = true;

        dialogueHolder.StartGuideDialogue(
            greetingStartLine,
            greetingEndLine,
            ShowChoices
        );
    }

    private void ShowChoices()
    {
        if (choicesPanel != null)
            choicesPanel.SetActive(true);

        SetChoiceLabels();

        isInteracting = true;
    }

    private void SetChoiceLabels()
    {
        if (choiceLabels.Length >= 4)
        {
            choiceLabels[0].text = "How does the radar work?";
            choiceLabels[1].text = "How do I deal with enemies?";
            choiceLabels[2].text = "What should I look out for?";
            choiceLabels[3].text = "That's all for now.";
        }
    }

    private void SelectOption(int option)
    {
        if (dialogueHolder.IsPlaying)
            return;

        if (choicesPanel != null)
            choicesPanel.SetActive(false);

        switch (option)
        {
            case 0:
                ShowTopic(radarStartLine, radarEndLine);
                break;

            case 1:
                ShowTopic(enemyStartLine, enemyEndLine);
                break;

            case 2:
                ShowTopic(hintsStartLine, hintsEndLine);
                break;

            case 3:
                EndConversation();
                break;
        }
    }

    private void ShowTopic(int startLine, int endLine)
    {
        dialogueHolder.StartGuideDialogue(
            startLine,
            endLine,
            ShowChoices
        );
    }

    private void EndConversation()
    {
        isInteracting = false;

        if (choicesPanel != null)
            choicesPanel.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // Optional: Add your inspect cursor or hover effect here.
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        // Optional: Reset your cursor here.
    }

    private void OnDestroy()
    {
        for (int i = 0; i < choiceButtons.Length; i++)
        {
            if (choiceButtons[i] != null)
                choiceButtons[i].onClick.RemoveAllListeners();
        }
    }
}
