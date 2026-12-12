
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DialogueSystem
{
    public class DialogueHolder : MonoBehaviour
    {
        public bool dialogueFinished = false;

        public bool IsPlaying => isPlaying;

        [Header("Dialogue Groups")]
        [SerializeField] private Transform introductionLines;
        [SerializeField] private Transform npcLines;
        [SerializeField] private Transform guideLines;
        [SerializeField] private Transform koHadiLines;

        [Header("Scene Music")]
        [SerializeField] private AudioSource sceneMusic;

        [Header("Dialogue Background")]
        [SerializeField] private Image dialogueBackground;


        [Header("CG Settings")]
        [SerializeField] private CGController cgController;

        [SerializeField] private CGEvent[] cgEvents;

        [System.Serializable]
        public class CGEvent
        {
            public int dialogueIndex;
            public Sprite cgSprite;
            public bool hideCG;
        }


        [Header("Dialogue Settings")]
        [SerializeField] private bool autoStart = true;

        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color inactiveColor = Color.black;
        [SerializeField] private float fadeDuration = 0.4f;

        [Header("UI Click Blocker")]
        [SerializeField] private GameObject uiBlocker;

        private List<DialogueLine> introductionDialogue =
            new List<DialogueLine>();

        private List<DialogueLine> npcDialogue =
            new List<DialogueLine>();

        private List<DialogueLine> guideDialogue =
    new List<DialogueLine>();

        private List<DialogueLine> koHadiDialogue =
    new List<DialogueLine>();
        private DialogueLine[] allDialogueLines;

        private bool isPlaying = false;

        private void Awake()
        {
            CollectLines(introductionLines, introductionDialogue);
            CollectLines(npcLines, npcDialogue);
            CollectLines(guideLines, guideDialogue);
            CollectLines(koHadiLines, koHadiDialogue);

            allDialogueLines =
                GetComponentsInChildren<DialogueLine>(true);

            DeactivateAllLines();

            if (uiBlocker != null)
            {
                uiBlocker.SetActive(false);
            }

            if (dialogueBackground != null)
            {
                dialogueBackground.enabled = true;
                dialogueBackground.color = inactiveColor;
            }
        }

        private void Start()
        {
            if (autoStart)
            {
                StartIntroduction();
            }
        }

        private void CollectLines(
            Transform parent,
            List<DialogueLine> dialogueList)
        {
            if (parent == null)
                return;

            DialogueLine[] foundLines =
                parent.GetComponentsInChildren<DialogueLine>(true);

            dialogueList.AddRange(foundLines);
        }

        public void StartIntroduction()
        {
            StartDialogue(introductionDialogue);
        }

        public void StartNPCDialogue(
    int startLine,
    int endLine,
    Action onComplete = null)
        {
            if (isPlaying)
                return;

            startLine = Mathf.Clamp(
                startLine, 0, npcDialogue.Count);

            endLine = Mathf.Clamp(
                endLine, startLine, npcDialogue.Count);

            if (startLine >= endLine)
                return;

            StartCoroutine(
                DialogueSequence(
                    npcDialogue,
                    startLine,
                    endLine,
                    onComplete
                )
            );
        }

        public void StartGuideDialogue(
    int startLine,
    int endLine,
    Action onComplete = null)
        {
            if (isPlaying)
                return;

            startLine = Mathf.Clamp(
                startLine, 0, guideDialogue.Count);

            endLine = Mathf.Clamp(
                endLine, startLine, guideDialogue.Count);

            if (startLine >= endLine)
                return;

            StartCoroutine(
                DialogueSequence(
                    guideDialogue,
                    startLine,
                    endLine,
                    onComplete
                )
            );
        }

        public void StartKoHadiDialogue(
    int startLine,
    int endLine,
    Action onComplete = null)
        {
            if (isPlaying)
                return;

            startLine = Mathf.Clamp(
                startLine, 0, koHadiDialogue.Count);

            endLine = Mathf.Clamp(
                endLine, startLine, koHadiDialogue.Count);

            if (startLine >= endLine)
                return;

            StartCoroutine(
                DialogueSequence(
                    koHadiDialogue,
                    startLine,
                    endLine,
                    onComplete
                )
            );
        }

        public void StartNPCDialogueWithMessage(
            int lineIndex,
            string message)
        {
            if (isPlaying)
                return;

            if (lineIndex < 0 || lineIndex >= npcDialogue.Count)
            {
                Debug.LogError("NPC reminder line index is invalid!");
                return;
            }

            DialogueLine selectedLine = npcDialogue[lineIndex];

            selectedLine.SetDialogueText(message);

            StartCoroutine(
                DialogueSequence(
                    npcDialogue,
                    lineIndex,
                    lineIndex + 1,
                    null
                )
            );
        }

        // NEW: Play dialogue belonging to a specific enemy.
        public void StartEnemyDialogue(Transform enemyDialogueParent,System.Action onComplete)
        {
            if (isPlaying)
                return;

            if (enemyDialogueParent == null)
            {
                onComplete?.Invoke();
                return;
            }

            DialogueLine[] foundLines =
                enemyDialogueParent.GetComponentsInChildren<DialogueLine>(true);

            List<DialogueLine> selectedLines =
                new List<DialogueLine>(foundLines);

            if (selectedLines.Count == 0)
            {
                onComplete?.Invoke();
                return;
            }

            StartCoroutine(
                DialogueSequence(
                    selectedLines,
                    0,
                    selectedLines.Count,
                    onComplete
                )
            );
        }

        private void StartDialogue(List<DialogueLine> lines)
        {
            StartDialogue(lines, 0, lines.Count);
        }

        private void StartDialogue(
            List<DialogueLine> lines,
            int startLine,
            int endLine)
        {
            if (isPlaying || startLine >= endLine)
                return;

            StartCoroutine(
                DialogueSequence(lines, startLine, endLine, null)
            );
        }

        private IEnumerator FadeBackground(Color targetColor)
        {
            if (dialogueBackground == null)
                yield break;

            Color startingColor = dialogueBackground.color;
            float elapsedTime = 0f;

            while (elapsedTime < fadeDuration)
            {
                elapsedTime += Time.deltaTime;

                dialogueBackground.color = Color.Lerp(
                    startingColor,
                    targetColor,
                    elapsedTime / fadeDuration
                );

                yield return null;
            }

            dialogueBackground.color = targetColor;
        }

        private IEnumerator DialogueSequence(
            List<DialogueLine> lines,
            int startLine,
            int endLine,
            Action onComplete)
        {
            isPlaying = true;
            dialogueFinished = false;

            if (uiBlocker != null)
            {
                uiBlocker.SetActive(true);
            }

            if (dialogueBackground != null)
                dialogueBackground.enabled = true;

            yield return StartCoroutine(
                FadeBackground(normalColor)
            );


            for (int i = startLine; i < endLine; i++)
            {
                DeactivateAllLines();

                DialogueLine line = lines[i];

                if (line == null)
                    continue;

                // Check whether this dialogue should trigger a CG.
                HandleCG(i);

                line.gameObject.SetActive(true);

                yield return new WaitUntil(() => line.finished);
            }

            DeactivateAllLines();

            yield return StartCoroutine(
                FadeBackground(inactiveColor)
            );

            dialogueFinished = true;
            isPlaying = false;

            if (uiBlocker != null)
            {
                uiBlocker.SetActive(false);
            }

            onComplete?.Invoke();
        }

        private void DeactivateAllLines()
        {
            if (allDialogueLines == null)
                return;

            foreach (DialogueLine line in allDialogueLines)
            {
                if (line != null)
                    line.gameObject.SetActive(false);
            }
        }


        private void HandleCG(int dialogueIndex)
        {
            if (cgController == null || cgEvents == null)
                return;

            foreach (CGEvent cgEvent in cgEvents)
            {
                if (cgEvent.dialogueIndex != dialogueIndex)
                    continue;

                if (cgEvent.hideCG)
                {
                    cgController.HideCG();
                }
                else if (cgEvent.cgSprite != null)
                {
                    cgController.ShowCG(cgEvent.cgSprite);
                }
            }
        }

    }
}
