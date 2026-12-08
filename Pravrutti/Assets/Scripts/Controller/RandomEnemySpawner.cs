
using DialogueSystem;
using NUnit.Framework.Interfaces;
using UnityEngine;

[System.Serializable]
public class EnemyContainer
{
    public GameObject enemy;

    [Range(0, 100)]
    public float probability;

    public bool isDefeated;

    public ItemData rewardItem;

    [Header("Enemy Introduction Sound")]
    public AudioClip introductionSound;

    [Header("Enemy Dialogue")]
    public Transform enemyDialogue;
}

public class RandomEnemySpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InventoryManager inventoryManager;
    [SerializeField] private EnemyHealthBar enemyHealthBar;
    [SerializeField] private DialogueHolder dialogueHolder;

    public EnemyContainer[] enemies;
    public RadarCombatController radar;

    [Header("No Enemy Dialogue")]
    [SerializeField] private Transform noEnemyDialogue;

    [Header("Introduction Sound")]
    [SerializeField] private AudioSource introductionAudioSource;

    [Header("Scene Music")]
    [SerializeField] private AudioSource sceneMusic;

    [Header("Enemy Music")]
    [SerializeField] private AudioSource enemyMusic;

    [Header("Spawn Probability")]
    public float currentRandom;

    [Header("Enemy Spawn Pity System")]
    [SerializeField] private float probabilityIncreasePerMiss = 10f;

    private int failedSpawnAttempts = 0;

    private bool isCheckingEnemy = false;


    // =========================================
    // INITIALIZATION
    // =========================================

    private void Awake()
    {
        if (enemyMusic != null)
        {
            enemyMusic.playOnAwake = false;
            enemyMusic.spatialBlend = 0f;
        }

        foreach (EnemyContainer enemyContainer in enemies)
        {
            if (enemyContainer != null &&
                enemyContainer.enemy != null)
            {
                enemyContainer.enemy.SetActive(false);
            }
        }

        if (radar != null)
        {
            radar.gameObject.SetActive(false);
        }
    }


    private void OnEnable()
    {
        CheckForEnemy();
    }


    // =========================================
    // AREA ENEMY CHECKS
    // =========================================

    private bool IsAreaCleared()
    {
        foreach (EnemyContainer enemyContainer in enemies)
        {
            if (enemyContainer == null ||
                enemyContainer.enemy == null)
                continue;

            if (!enemyContainer.isDefeated)
            {
                return false;
            }
        }

        return true;
    }


    private int CountRemainingEnemies()
    {
        int count = 0;

        foreach (EnemyContainer enemyContainer in enemies)
        {
            if (enemyContainer != null &&
                enemyContainer.enemy != null &&
                !enemyContainer.isDefeated)
            {
                count++;
            }
        }

        return count;
    }


    // =========================================
    // UPDATE ENEMY HEALTH
    // =========================================

    public void UpdateEnemyHealth(int currentHealth, int maxHealth)
    {
        if (enemyHealthBar != null)
        {
            enemyHealthBar.SetHealth(currentHealth, maxHealth);

            Debug.Log(
                "Updating health bar: " +
                currentHealth + "/" + maxHealth
            );
        }
        else
        {
            Debug.LogWarning("Enemy Health Bar is not assigned!");
        }
    }


    // =========================================
    // ENEMY DEFEATED
    // =========================================

    public void SetEnemyDefeated(GameObject enemy)
    {
        foreach (EnemyContainer enemyContainer in enemies)
        {
            if (enemyContainer == null ||
                enemyContainer.enemy != enemy)
                continue;

            // Prevent duplicate rewards.
            if (enemyContainer.isDefeated)
                return;

            // Mark this particular enemy as defeated.
            enemyContainer.isDefeated = true;

            Debug.Log(
                enemy.name +
                " defeated! Remaining enemies: " +
                CountRemainingEnemies()
            );


            // Give inventory reward.
            if (inventoryManager != null &&
                enemyContainer.rewardItem != null)
            {
                inventoryManager.AddItem(enemyContainer.rewardItem);
            }


            // Stop enemy music.
            if (enemyMusic != null)
            {
                enemyMusic.Stop();
            }


            // Resume scene music.
            if (sceneMusic != null)
            {
                sceneMusic.UnPause();
            }


            // Hide enemy health bar.
            if (enemyHealthBar != null)
            {
                enemyHealthBar.gameObject.SetActive(false);
            }


            // End player battle.
            if (radar != null && radar.player != null)
            {
                radar.player.EndBattle();
            }


            // Deactivate defeated enemy.
            enemyContainer.enemy.SetActive(false);


            // Disable radar.
            if (radar != null)
            {
                radar.gameObject.SetActive(false);
            }


            // Check whether the entire area is cleared.
            if (IsAreaCleared())
            {
                Debug.Log("ALL ENEMIES DEFEATED! AREA CLEARED.");
            }
            else
            {
                Debug.Log(
                    "Other enemies are still remaining in this area."
                );
            }

            return;
        }

        Debug.LogWarning(
            "Could not find this enemy in the area's enemy list: " +
            enemy.name
        );
    }


    // =========================================
    // CHECK FOR ENEMY
    // =========================================

    public void CheckForEnemy()
    {
        // Prevent overlapping checks.
        if (isCheckingEnemy)
            return;

        // Stop if every enemy in this area is defeated.
        if (IsAreaCleared())
        {
            Debug.Log("Area cleared. No more enemies or dialogue.");

            return;
        }

        isCheckingEnemy = true;


        // Calculate probability of remaining enemies.
        float totalProbability = 0f;

        foreach (EnemyContainer enemyContainer in enemies)
        {
            if (enemyContainer == null ||
                enemyContainer.enemy == null ||
                enemyContainer.isDefeated)
                continue;

            totalProbability += enemyContainer.probability;
        }


        // Safety check.
        if (totalProbability <= 0f)
        {
            Debug.Log("No valid enemy probability available.");

            isCheckingEnemy = false;
            return;
        }


        // Calculate spawn chance with pity system.
        float spawnChance = Mathf.Min(
            100f,
            totalProbability +
            (failedSpawnAttempts * probabilityIncreasePerMiss)
        );

        currentRandom = Random.Range(0f, 100f);

        Debug.Log(
            "Enemy spawn chance: " +
            spawnChance + "%"
        );


        // =====================================
        // FAILED SPAWN
        // =====================================

        if (currentRandom >= spawnChance)
        {
            failedSpawnAttempts++;

            Debug.Log(
                "No enemy appeared! Failed attempts: " +
                failedSpawnAttempts
            );

            isCheckingEnemy = false;

            ShowNoEnemyDialogue();

            return;
        }


        // =====================================
        // SELECT RANDOM ENEMY
        // =====================================

        float enemyRandom = Random.Range(0f, totalProbability);

        float cumulativeProbability = 0f;

        EnemyContainer selectedEnemy = null;

        foreach (EnemyContainer enemyContainer in enemies)
        {
            if (enemyContainer == null ||
                enemyContainer.enemy == null ||
                enemyContainer.isDefeated)
                continue;

            cumulativeProbability += enemyContainer.probability;

            if (enemyRandom < cumulativeProbability)
            {
                selectedEnemy = enemyContainer;
                break;
            }
        }


        if (selectedEnemy == null)
        {
            isCheckingEnemy = false;
            return;
        }


        // Reset pity system.
        failedSpawnAttempts = 0;

        Debug.Log(
            "Enemy selected: " +
            selectedEnemy.enemy.name
        );


        // Activate enemy.
        selectedEnemy.enemy.SetActive(true);


        // Play introduction sound.
        if (introductionAudioSource != null &&
            selectedEnemy.introductionSound != null)
        {
            introductionAudioSource.PlayOneShot(
                selectedEnemy.introductionSound
            );
        }


        // Pause scene music.
        if (sceneMusic != null)
        {
            sceneMusic.Pause();
        }


        // Start enemy music.
        if (enemyMusic != null &&
            !enemyMusic.isPlaying)
        {
            enemyMusic.Play();
        }


        // =====================================
        // ENEMY INTRODUCTION DIALOGUE
        // =====================================

        if (dialogueHolder != null &&
            selectedEnemy.enemyDialogue != null)
        {
            Debug.Log("Starting enemy dialogue!");

            dialogueHolder.StartEnemyDialogue(
                selectedEnemy.enemyDialogue,
                () =>
                {
                    ActivateEnemyRadar(selectedEnemy);
                }
            );
        }
        else
        {
            Debug.LogWarning(
                "Enemy dialogue missing. Activating radar directly."
            );

            ActivateEnemyRadar(selectedEnemy);
        }
    }


    // =========================================
    // NO ENEMY DIALOGUE
    // =========================================

    private void ShowNoEnemyDialogue()
    {
        // Double-check that the area isn't cleared.
        if (IsAreaCleared())
        {
            Debug.Log("Area cleared. Skipping No Enemy dialogue.");
            return;
        }

        Debug.Log("Playing no-enemy dialogue!");

        if (dialogueHolder != null &&
            noEnemyDialogue != null)
        {
            dialogueHolder.StartEnemyDialogue(
                noEnemyDialogue,
                () =>
                {
                    Debug.Log("No-enemy dialogue finished!");
                }
            );
        }
        else
        {
            Debug.LogWarning(
                "DialogueHolder or No Enemy Dialogue is missing!"
            );
        }
    }


    // =========================================
    // ACTIVATE RADAR
    // =========================================

    private void ActivateEnemyRadar(EnemyContainer enemyContainer)
    {
        // Make sure the enemy is still available.
        if (enemyContainer == null ||
            enemyContainer.isDefeated ||
            enemyContainer.enemy == null ||
            !enemyContainer.enemy.activeInHierarchy)
        {
            return;
        }


        // Reset enemy health bar.
        if (enemyHealthBar != null)
        {
            enemyHealthBar.SetHealth(100, 100);
            enemyHealthBar.FadeIn();
        }


        // Start player battle.
        if (radar != null && radar.player != null)
        {
            radar.player.BeginBattle();
        }


        // Configure and activate radar.
        if (radar != null)
        {
            radar.SetEnemy(this, enemyContainer.enemy);
            radar.gameObject.SetActive(true);
        }

        // Allow another check after this encounter finishes.
        isCheckingEnemy = false;
    }
}
