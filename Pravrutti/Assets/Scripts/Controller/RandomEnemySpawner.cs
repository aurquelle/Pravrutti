
using DialogueSystem;
using NUnit.Framework.Interfaces;
using UnityEngine.UI;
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

    [Header("Spawn Order")]
    public int spawnOrder;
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

    [Header("First Battle Tutorial")]
    [SerializeField] private GameObject firstBattleTutorial;
    [SerializeField] private Button continueTutorialButton;

    private const string TutorialKey = "HasSeenFirstBattleTutorial";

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

    private int GetCurrentSpawnOrder()
    {
        int nextOrder = int.MaxValue;

        foreach (EnemyContainer enemyContainer in enemies)
        {
            if (enemyContainer == null ||
                enemyContainer.enemy == null ||
                enemyContainer.isDefeated)
                continue;

            if (enemyContainer.spawnOrder < nextOrder)
            {
                nextOrder = enemyContainer.spawnOrder;
            }
        }

        return nextOrder;
    }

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


            // Stop combat and clear all old radar blips.
            if (radar != null)
            {
                radar.StopCombat();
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


        // =====================================
        // FIND CURRENT SPAWN ORDER
        // =====================================

        int currentOrder = GetCurrentSpawnOrder();

        if (currentOrder == int.MaxValue)
        {
            Debug.Log("All enemies defeated.");
            isCheckingEnemy = false;
            return;
        }

        Debug.Log("Current enemy spawn order: " + currentOrder);


        // =====================================
        // CALCULATE CURRENT ENEMY PROBABILITY
        // =====================================

        float totalProbability = 0f;

        foreach (EnemyContainer enemyContainer in enemies)
        {
            if (enemyContainer == null ||
                enemyContainer.enemy == null ||
                enemyContainer.isDefeated ||
                enemyContainer.spawnOrder != currentOrder)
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


        // =====================================
        // CALCULATE SPAWN CHANCE WITH PITY
        // =====================================

        float spawnChance = Mathf.Min(
            100f,
            totalProbability +
            (failedSpawnAttempts * probabilityIncreasePerMiss)
        );

        currentRandom = Random.Range(0f, 100f);

        Debug.Log("Enemy spawn chance: " + spawnChance + "%");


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
        // SELECT ENEMY FROM CURRENT ORDER
        // =====================================

        float enemyRandom = Random.Range(0f, totalProbability);

        float cumulativeProbability = 0f;

        EnemyContainer selectedEnemy = null;

        foreach (EnemyContainer enemyContainer in enemies)
        {
            if (enemyContainer == null ||
                enemyContainer.enemy == null ||
                enemyContainer.isDefeated ||
                enemyContainer.spawnOrder != currentOrder)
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


        // =====================================
        // RESET PITY SYSTEM
        // =====================================

        failedSpawnAttempts = 0;

        Debug.Log("Enemy selected: " + selectedEnemy.enemy.name);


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
                () => ShowTutorialOrStartBattle(selectedEnemy)
            );
        }
        else
        {
            Debug.LogWarning(
                "Enemy dialogue missing. Activating radar directly."
            );

            ShowTutorialOrStartBattle(selectedEnemy);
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

        if (radar != null)
        {
            // Assign the new enemy first.
            radar.SetEnemy(this, enemyContainer.enemy);

            // Enable the radar GameObject.
            radar.gameObject.SetActive(true);

            // IMPORTANT: Start radar rotation and blip spawning.
            radar.StartCombat();
        }

        isCheckingEnemy = false;
    }

    private void ShowTutorialOrStartBattle(EnemyContainer enemyContainer)
    {
        // If the player has already seen the tutorial,
        // start the battle immediately.
        if (PlayerPrefs.GetInt(TutorialKey, 0) == 1)
        {
            ActivateEnemyRadar(enemyContainer);
            return;
        }

        // Show the tutorial.
        firstBattleTutorial.SetActive(true);

        // Prevent duplicate button events.
        continueTutorialButton.onClick.RemoveAllListeners();

        continueTutorialButton.onClick.AddListener(() =>
        {
            // Hide the tutorial.
            firstBattleTutorial.SetActive(false);

            // Remember that the tutorial has been seen.
            PlayerPrefs.SetInt(TutorialKey, 1);
            PlayerPrefs.Save();

            // Finally, start the battle.
            ActivateEnemyRadar(enemyContainer);
        });
    }

}
