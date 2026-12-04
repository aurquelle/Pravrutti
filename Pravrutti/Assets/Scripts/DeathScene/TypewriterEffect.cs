using UnityEngine.InputSystem;
using System.Collections;
using TMPro;
using UnityEngine;

public class TypewriterEffect : MonoBehaviour
{
    [Header("Text Settings")]
    [SerializeField] private TMP_Text dialogueText;

    [TextArea(3, 5)]
    [SerializeField] private string message = "YOU HAVE BEEN FOUND.";

    [SerializeField] private float typingSpeed = 0.06f;
    [SerializeField] private float startDelay = 1f;

    [Header("Typing Sound")]
    [SerializeField] private AudioSource typingAudioSource;
    [SerializeField] private AudioClip typingSound;
    [SerializeField] private float typingVolume = 0.5f;
    [SerializeField] private float minPitch = 0.9f;
    [SerializeField] private float maxPitch = 1.1f;

    [Header("Text Shake")]
    [SerializeField] private bool enableTextShake = true;
    [SerializeField] private float shakeAmount = 1.5f;
    [SerializeField] private float shakeSpeed = 15f;

    private Coroutine shakeCoroutine;
    private Vector3[][] originalVertices;

    [Header("Button References")]
    [SerializeField] private CanvasGroup retryButton;
    [SerializeField] private CanvasGroup mainMenuButton;

    [Header("Button Fade Settings")]
    [SerializeField] private float buttonDelay = 0.5f;
    [SerializeField] private float fadeDuration = 1f;

    private bool skipTyping = false;
    private bool typingFinished = false;

    private void Start()
    {
        dialogueText.text = "";

        SetButtonAlpha(retryButton, 0f);
        SetButtonAlpha(mainMenuButton, 0f);

        StartCoroutine(PlaySequence());
    }

    private void Update()
    {
        // Allow clicking anywhere to skip the typing animation.
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame &&
            !typingFinished)
        {
            skipTyping = true;
        }
    }

    private IEnumerator PlaySequence()
    {
        yield return new WaitForSeconds(startDelay);

        foreach (char letter in message)
        {
            // Stop typing immediately if the player clicks.
            if (skipTyping)
                break;

            dialogueText.text += letter;

            // Play typing sound for visible characters.
            if (!char.IsWhiteSpace(letter) &&
                typingAudioSource != null &&
                typingSound != null)
            {
                typingAudioSource.pitch = Random.Range(minPitch, maxPitch);
                typingAudioSource.PlayOneShot(typingSound, typingVolume);
            }

            yield return new WaitForSeconds(typingSpeed);
        }

        // Show the complete message if typing was skipped.
        dialogueText.text = message;

        // Stop any remaining typing sound.
        if (typingAudioSource != null)
            typingAudioSource.Stop();

        typingFinished = true;

        dialogueText.ForceMeshUpdate();

        if (enableTextShake)
            shakeCoroutine = StartCoroutine(ShakeText());

        yield return new WaitForSeconds(buttonDelay);

        yield return StartCoroutine(FadeInButtons());
    }

    private IEnumerator ShakeText()
    {
        dialogueText.ForceMeshUpdate();

        TMP_TextInfo textInfo = dialogueText.textInfo;

        originalVertices = new Vector3[textInfo.meshInfo.Length][];

        for (int i = 0; i < textInfo.meshInfo.Length; i++)
        {
            originalVertices[i] =
                textInfo.meshInfo[i].vertices.Clone() as Vector3[];
        }

        while (true)
        {
            dialogueText.ForceMeshUpdate();
            textInfo = dialogueText.textInfo;

            for (int i = 0; i < textInfo.characterCount; i++)
            {
                TMP_CharacterInfo characterInfo =
                    textInfo.characterInfo[i];

                if (!characterInfo.isVisible)
                    continue;

                int materialIndex = characterInfo.materialReferenceIndex;
                int vertexIndex = characterInfo.vertexIndex;

                Vector3[] vertices =
                    textInfo.meshInfo[materialIndex].vertices;

                Vector3 offset = new Vector3(
                    Random.Range(-shakeAmount, shakeAmount),
                    Random.Range(-shakeAmount, shakeAmount),
                    0f
                );

                for (int j = 0; j < 4; j++)
                {
                    vertices[vertexIndex + j] += offset;
                }
            }

            for (int i = 0; i < textInfo.meshInfo.Length; i++)
            {
                textInfo.meshInfo[i].mesh.vertices =
                    textInfo.meshInfo[i].vertices;

                dialogueText.UpdateGeometry(
                    textInfo.meshInfo[i].mesh,
                    i
                );
            }

            yield return new WaitForSeconds(1f / shakeSpeed);
        }
    }

    private void SetButtonAlpha(CanvasGroup button, float alpha)
    {
        if (button == null)
            return;

        button.alpha = alpha;
        button.interactable = alpha >= 1f;
        button.blocksRaycasts = alpha >= 1f;
    }

    private IEnumerator FadeInButtons()
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            float alpha = Mathf.Clamp01(elapsed / fadeDuration);

            SetButtonAlpha(retryButton, alpha);
            SetButtonAlpha(mainMenuButton, alpha);

            yield return null;
        }

        SetButtonAlpha(retryButton, 1f);
        SetButtonAlpha(mainMenuButton, 1f);
    }
}

