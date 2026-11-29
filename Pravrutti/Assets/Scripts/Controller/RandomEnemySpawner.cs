using NUnit.Framework.Interfaces;
using UnityEngine;

[System.Serializable]
public class EnemyContainer
{
    public GameObject enemy;
    [Range(0,100)]
    public float probability;
    public bool isDefeated;

    public ItemData rewardItem;

}

public class RandomEnemySpawner : MonoBehaviour
{
    [SerializeField] private InventoryManager inventoryManager;
    public EnemyContainer[] enemies;
    public RadarCombatController radar;

    public float currentRandom;

    private void Awake()
    {
        foreach (EnemyContainer enemyContainer in enemies)
        {
            enemyContainer.enemy.SetActive(false);
        }

        radar.gameObject.SetActive(false);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    private void OnEnable()
    {
        CheckForEnemy();
    }

    // Update is called once per frame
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

                // Add the enemy's reward to the inventory.
                if (inventoryManager != null)
                {
                    inventoryManager.AddItem(enemyContainer.rewardItem);
                }
                else
                {
                    Debug.LogWarning("Inventory Manager is not assigned!");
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
            if (currentRandom <= cumulativeProbability && !enemyContainer.isDefeated)
            {
                enemyContainer.enemy.SetActive(true);
                radar.SetEnemy(this, enemyContainer.enemy);

                radar.gameObject.SetActive(true);
                break;
            }
        }
    }
}
