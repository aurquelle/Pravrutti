
using UnityEngine;
using UnityEngine.UI;

public class VHSFlicker : MonoBehaviour
{
    [Header("VHS Overlay")]
    [SerializeField] private Image overlay;

    [Header("Flicker Settings")]
    [SerializeField] private float minAlpha = 0.05f;
    [SerializeField] private float maxAlpha = 0.2f;
    [SerializeField] private float flickerSpeed = 0.08f;

    private float timer;

    private void Update()
    {
        timer += Time.unscaledDeltaTime;

        if (timer >= flickerSpeed)
        {
            timer = 0f;

            Color color = overlay.color;
            color.a = Random.Range(minAlpha, maxAlpha);

            overlay.color = color;
        }
    }
}
