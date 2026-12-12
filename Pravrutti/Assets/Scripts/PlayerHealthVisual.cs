
using UnityEngine;

public class PlayerHealthVisual : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerCombatHealth playerHealth;
    [SerializeField] private SpriteRenderer playerSprite;

    [Header("Character Sprites")]
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite damagedSprite;
    [SerializeField] private Sprite criticalSprite;

    [Header("Health Thresholds")]
    [Range(0f, 1f)]
    [SerializeField] private float damagedThreshold = 0.6f;

    [Range(0f, 1f)]
    [SerializeField] private float criticalThreshold = 0.3f;

    private Sprite currentSprite;

    private void Awake()
    {
        UpdateHealthSprite();
    }

    public void UpdateHealthSprite()
    {
        if (playerHealth == null || playerSprite == null)
        {
            Debug.LogWarning("Player Health Visual references missing!");
            return;
        }

        if (playerHealth.maxHealth <= 0)
            return;

        float healthPercentage =
            (float)playerHealth.currentHealth /
            playerHealth.maxHealth;

        Sprite targetSprite;

        if (healthPercentage <= criticalThreshold)
        {
            targetSprite = criticalSprite;
        }
        else if (healthPercentage <= damagedThreshold)
        {
            targetSprite = damagedSprite;
        }
        else
        {
            targetSprite = normalSprite;
        }

        if (targetSprite == null)
        {
            Debug.LogWarning("The selected health sprite is missing!");
            return;
        }

        if (currentSprite == targetSprite)
            return;

        currentSprite = targetSprite;
        playerSprite.sprite = currentSprite;

        Debug.Log("Changed player appearance: " + currentSprite.name);
    }
}
