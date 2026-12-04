

using UnityEngine;

public class PlayerCombatHealth : MonoBehaviour
{
    [Header("Player Health")]
    public int maxHealth = 100;
    public int currentHealth = 100;

    [Header("Health Bar")]
    public PlayerHealthBar playerHealthBar;

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        Debug.Log("Player Health: " + currentHealth);


        if (playerHealthBar != null)
        {
            playerHealthBar.SetHealth(currentHealth, maxHealth);
        }
        else
        {
            Debug.LogError("Player Health Bar is not assigned!");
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

        // Display the player's current health.
        playerHealthBar.SetHealth(currentHealth, maxHealth);

        // Fade in the health bar.
        playerHealthBar.FadeIn();
    }

    public void EndBattle()
    {
        if (playerHealthBar != null)
        {
            playerHealthBar.FadeOut();
        }
    }

    void Die()
    {
        Debug.Log("Player defeated!");

        EndBattle();

        // Add game-over sequence here.
    }
}
