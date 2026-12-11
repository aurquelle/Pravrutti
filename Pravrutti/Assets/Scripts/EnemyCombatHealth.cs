using UnityEngine;

public class EnemyCombatHealth : MonoBehaviour
{
    [Header("Enemy Health")]
    public int maxHealth = 100;
    public int currentHealth = 100;

    public RandomEnemySpawner spawner;

    [Header("Unique Hit Sound")]
    [SerializeField] private AudioClip hitSound;
    [SerializeField, Range(0f, 1f)] private float hitSoundVolume = 1f;

    public AudioClip HitSound => hitSound;
    public float HitSoundVolume => hitSoundVolume;

    public void TakeDamage(int damage)
    {
        // Prevent damage after defeat.
        if (currentHealth <= 0)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        Debug.Log("Ghost Health: " + currentHealth);

        // Update the shared enemy health bar.
        if (spawner != null)
        {
            spawner.UpdateEnemyHealth(currentHealth, maxHealth);
        }
        else
        {
            Debug.LogWarning("Enemy Spawner is not assigned!");
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Ghost defeated!");

        if (spawner != null)
        {
            spawner.SetEnemyDefeated(gameObject);
        }
    }
}
