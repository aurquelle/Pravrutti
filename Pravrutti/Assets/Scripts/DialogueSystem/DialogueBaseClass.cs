
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace DialogueSystem
{
    public class DialogueBaseClass : MonoBehaviour
    {
        public bool finished { get; private set; }

        protected IEnumerator WriteText(
            string input,
            Text textHolder,
            AudioClip sound,
            float delayBetweenLines)
        {
            finished = false;
            textHolder.text = "";

            // Typewriter animation
            for (int i = 0; i < input.Length; i++)
            {
                // Check for click or Space to skip typing
                if (SkipPressed())
                {
                    textHolder.text = input;
                    break;
                }

                textHolder.text += input[i];

                if (sound != null)
                    SoundManager.instance.PlaySound(sound);

                yield return new WaitForSeconds(0.01f);
            }

            // Make sure the entire sentence is visible
            textHolder.text = input;

            // Wait for another click or Space to continue
            yield return new WaitUntil(() => SkipPressed());

            finished = true;
        }

        private bool SkipPressed()
        {
            return (Keyboard.current != null &&
                    Keyboard.current.spaceKey.wasPressedThisFrame) ||
                   (Mouse.current != null &&
                    Mouse.current.leftButton.wasPressedThisFrame);
        }
    }
}
