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
    [SerializeField] private InventoryManager inventoryManager;
    [SerializeField] private EnemyHealthBar enemyHealthBar;

    public EnemyContainer[] enemies;
    public RadarCombatController radar;

    [Header("Introduction Sound")]
    [SerializeField] private AudioSource introductionAudioSource;

    [Header("Scene Music")]
    [SerializeField] private AudioSource sceneMusic;

    [Header("Enemy Music")]
    [SerializeField] private AudioSource enemyMusic;

    [SerializeField] private DialogueHolder dialogueHolder;

    public float currentRandom;

    public void UpdateEnemyHealth(int currentHealth, int maxHealth)
    {
        if (enemyHealthBar != null)
        {
            enemyHealthBar.SetHealth(currentHealth, maxHealth);
            Debug.Log("Updating health bar: " + currentHealth + "/" + maxHealth);
        }
        else
        {
            Debug.LogWarning("Enemy Health Bar is not assigned!");
        }
    }

    private void Awake()
    {
        if (enemyMusic != null)
        {
            enemyMusic.playOnAwake = false;
            enemyMusic.spatialBlend = 0f;
        }

        foreach (EnemyContainer enemyContainer in enemies)
        {
            enemyContainer.enemy.SetActive(false);
        }

        radar.gameObject.SetActive(false);
    }

    void Start()
    {

    }

    private void OnEnable()
    {
        CheckForEnemy();
    }

    void Update()
    {

    }

    public void SetEnemyDefeated(GameObject enemy)
    {
        foreach (EnemyContainer enemyContainer in enemies)
        {
            if (enemyContainer.enemy == enemy)
            {
                // Prevent awarding the same enemy twice.
                if (enemyContainer.isDefeated)
                    return;

                enemyContainer.isDefeated = true;
                Debug.Log("Enemy defeated! Stopping enemy music.");

                // Add the enemy's reward to the inventory.
                if (inventoryManager != null)
                {
                    inventoryManager.AddItem(enemyContainer.rewardItem);
                }
                else
                {
                    Debug.LogWarning("Inventory Manager is not assigned!");
                }

                // Stop enemy music.
                if (enemyMusic != null)
                {
                    enemyMusic.Stop();
                    Debug.Log("Enemy music stopped after defeat!");
                }

                if (sceneMusic != null)
                {
                    sceneMusic.UnPause();
                }

                // Hide the shared enemy health bar.
                if (enemyHealthBar != null)
                {
                    enemyHealthBar.gameObject.SetActive(false);
                }

                // Fade out the player's health bar.
                if (radar != null && radar.player != null)
                {
                    radar.player.EndBattle();
                }

                // Deactivate the defeated enemy.
                enemyContainer.enemy.SetActive(false);

                // Disable the radar.
                if (radar != null)
                    radar.gameObject.SetActive(false);

                return;
            }
        }
    }

    public void CheckForEnemy()
    {
        currentRandom = Random.Range(0, 100);

        float cumulativeProbability = 0f;

        foreach (EnemyContainer enemyContainer in enemies)
        {
            cumulativeProbability += enemyContainer.probability;

            if (currentRandom <= cumulativeProbability &&
                !enemyContainer.isDefeated)
            {
                enemyContainer.enemy.SetActive(true);

                // Play this enemy's unique introduction sound.
                if (introductionAudioSource != null &&
                    enemyContainer.introductionSound != null)
                {
                    introductionAudioSource.PlayOneShot(
                        enemyContainer.introductionSound
                    );
                }

                if (sceneMusic != null)
                {
                    sceneMusic.Pause();
                }

                enemyMusic.Play();

                // Start enemy music.
                if (enemyMusic != null && !enemyMusic.isPlaying)
                {
                    enemyMusic.Play();
                }

                Debug.Log("Enemy selected: " + enemyContainer.enemy.name);

                // Play enemy dialogue BEFORE activating radar.
                if (dialogueHolder != null &&
                    enemyContainer.enemyDialogue != null)
                {
                    Debug.Log("Starting enemy dialogue!");

                    dialogueHolder.StartEnemyDialogue(
                        enemyContainer.enemyDialogue,
                        () => ActivateEnemyRadar(enemyContainer)
                    );
                }
                else
                {
                    Debug.LogWarning(
                        "DialogueHolder or enemy dialogue is missing. Activating radar directly."
                    );

                    ActivateEnemyRadar(enemyContainer);
                }

                break;
            }
        }
    }

    // Activate radar after the introduction finishes.
    private void ActivateEnemyRadar(EnemyContainer enemyContainer)
    {
        if (enemyContainer.isDefeated ||
            enemyContainer.enemy == null ||
            !enemyContainer.enemy.activeInHierarchy)
            return;


        // Reset health bar for the new encounter.
        if (enemyHealthBar != null)
        {
            enemyHealthBar.SetHealth(100, 100);
            enemyHealthBar.FadeIn();
        }

        // Fade in the player's health bar.
        if (radar.player != null)
        {
            radar.player.BeginBattle();
        }

        radar.SetEnemy(this, enemyContainer.enemy);
        radar.gameObject.SetActive(true);
    }
}