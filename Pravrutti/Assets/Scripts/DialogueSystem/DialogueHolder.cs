using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DialogueSystem
{
    public class DialogueHolder : MonoBehaviour
    {
        public bool dialogueFinished = false;

        [Header("Dialogue Groups")]
        [SerializeField] private Transform introductionLines;
        [SerializeField] private Transform npcLines;

        [Header("Dialogue Background")]
        [SerializeField] private Image dialogueBackground;

        [Header("Dialogue Settings")]
        [SerializeField] private bool autoStart = true;

        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color inactiveColor = Color.black;
        [SerializeField] private float fadeDuration = 0.4f;

        private List<DialogueLine> introductionDialogue =
            new List<DialogueLine>();

        private List<DialogueLine> npcDialogue =
            new List<DialogueLine>();

        private bool isPlaying = false;

        private void Awake()
        {
            CollectLines(introductionLines, introductionDialogue);
            CollectLines(npcLines, npcDialogue);

            DeactivateAllLines();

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

        public void StartNPCDialogue(int startLine, int endLine)
        {
            if (isPlaying)
                return;

            startLine = Mathf.Clamp(
                startLine, 0, npcDialogue.Count);

            endLine = Mathf.Clamp(
                endLine, startLine, npcDialogue.Count);

            StartDialogue(npcDialogue, startLine, endLine);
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

            isPlaying = true;
            dialogueFinished = false;

            StartCoroutine(
                DialogueSequence(lines, startLine, endLine)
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
            int endLine)
        {
            if (dialogueBackground != null)
                dialogueBackground.enabled = true;

            yield return StartCoroutine(
                FadeBackground(normalColor)
            );

            for (int i = startLine; i < endLine; i++)
            {
                DeactivateAllLines();

                DialogueLine line = lines[i];

                line.gameObject.SetActive(true);

                yield return new WaitUntil(() => line.finished);
            }

            DeactivateAllLines();

            yield return StartCoroutine(
                FadeBackground(inactiveColor)
            );

            dialogueFinished = true;
            isPlaying = false;
        }

        private void DeactivateAllLines()
        {
            foreach (DialogueLine line in introductionDialogue)
            {
                if (line != null)
                    line.gameObject.SetActive(false);
            }

            foreach (DialogueLine line in npcDialogue)
            {
                if (line != null)
                    line.gameObject.SetActive(false);
            }
        }
    }
}
