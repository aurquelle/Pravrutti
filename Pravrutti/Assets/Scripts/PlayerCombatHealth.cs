
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerCombatHealth : MonoBehaviour
{
    [Header("Player Health")]
    public int maxHealth = 100;
    public int currentHealth = 100;

    [Header("Health Bar")]
    public PlayerHealthBar playerHealthBar;

    [Header("Death Transition")]
    [SerializeField] private string deathTransitionSceneName = "DeathScreen";

    [Header("Hit Effect")]
    [SerializeField] private PlayerHitShake hitShake;

    [Header("Health Appearance")]
    [SerializeField] private PlayerHealthVisual healthVisual;

    private bool isDead = false;

    public void TakeDamage(int damage)
    {
        if (isDead || currentHealth <= 0)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        Debug.Log("Player Health: " + currentHealth);

        // Tremble character when hit.
        if (hitShake != null)
        {
            hitShake.PlayHitShake();
        }

        if (playerHealthBar != null)
        {
            playerHealthBar.SetHealth(currentHealth, maxHealth);
        }
        else
        {
            Debug.LogError("Player Health Bar is not assigned!");
        }

        if (healthVisual != null)
        {
            Debug.Log("Calling PlayerHealthVisual!");

            healthVisual.UpdateHealthSprite();
        }
        else
        {
            Debug.LogWarning("PlayerHealthVisual is NOT assigned!");
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void BeginBattle()
    {
        if (playerHealthBar == null)
            return;

        playerHealthBar.SetHealth(currentHealth, maxHealth);
        playerHealthBar.FadeIn();
    }

    public void EndBattle()
    {
        if (playerHealthBar != null)
        {
            playerHealthBar.FadeOut();
        }
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log("Player defeated!");

        EndBattle();

        SceneManager.LoadScene(deathTransitionSceneName);
    }
}
