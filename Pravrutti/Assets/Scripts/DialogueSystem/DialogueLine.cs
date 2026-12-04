
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace DialogueSystem
{
    public class DialogueLine : DialogueBaseClass
    {
        private Text textHolder;
        private Coroutine dialogueCoroutine;

        public void SetDialogueText(string newText)
        {
            input = newText;
        }

        [SerializeField] private string input;

        [Header("Time parameters")]
        [SerializeField] private float delayBetweenLines;

        [Header("Sound")]
        [SerializeField] private AudioClip sound;

        [Header("Background")]
        [SerializeField] private Image image;

        private void Awake()
        {
            textHolder = GetComponent<Text>();
        }

        private void OnEnable()
        {
            if (dialogueCoroutine != null)
                StopCoroutine(dialogueCoroutine);

            dialogueCoroutine = StartCoroutine(
                WriteText(input, textHolder, sound, delayBetweenLines)
            );
        }

        private void OnDisable()
        {
            // Stop the dialogue coroutine.
            if (dialogueCoroutine != null)
            {
                StopCoroutine(dialogueCoroutine);
                dialogueCoroutine = null;
            }

            // Clear the text when this dialogue line is disabled.
            if (textHolder != null)
            {
                textHolder.text = "";
            }
        }
    }
}
