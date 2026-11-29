using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using DialogueSystem;

public class PrologueController : MonoBehaviour
{
    public string sceneName;
    public DialogueHolder dialogueHolder;

    void Update()
    {
        // Don't allow scene transition while dialogue is playing
        if (!dialogueHolder.dialogueFinished)
            return;

        // Allow scene transition only after dialogue is finished
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}