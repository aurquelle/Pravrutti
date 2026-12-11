using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class RadarCombatController : MonoBehaviour
{
    public RandomEnemySpawner enemySpawner;
    public GameObject activeEnemy;

    [Header("Radar Sound Effects")]
    [SerializeField] private AudioSource sfxSource;

    [SerializeField] private AudioClip weakPointHitSound;
    [SerializeField] private AudioClip attackInterceptSound;
    [SerializeField] private AudioClip missSound;
    [SerializeField] private AudioClip playerHitSound;

    [Header("Radar References")]
    public Transform radarPointer;
    public Transform radarBlips;

    [Header("Dot Prefabs")]
    public GameObject weakPointPrefab;
    public GameObject attackPointPrefab;

    [Header("Rotation")]
    public float rotationSpeed = 180f;
    public float pointerAngle = 0f;

    [Header("Radar Size")]
    public float radarRadius = 0.85f;
    public float minimumSpawnRadius = 0.45f;
    public float maximumSpawnRadius = 0.85f;

    [Header("Click Accuracy")]
    public float hitTolerance = 8f;

    [Header("Weak Point Settings")]
    public float weakPointInterval = 3f;
    public float weakPointLifetime = 8f;
    public int weakPointDamage = 90;

    [Header("Incoming Attack Settings")]
    public float attackInterval = 5f;
    public float attackTravelTime = 6f;
    public int attackDamage = 10;

    [Header("Combat References")]
    public EnemyCombatHealth enemy;
    public PlayerCombatHealth player;
    public EnemyHitEffect enemyHitEffect;

    private void PlayRadarSound(AudioClip clip, float volume = 1f)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip, volume);
        }
    }
    private class RadarDot
    {
        public GameObject gameObject;
        public float angle;
        public float radius;
        public float lifetime;
        public float travelTime;
        public float initialTravelTime;
        public bool isAttack;
    }

    private List<RadarDot> activeDots =
        new List<RadarDot>();

    private float weakPointTimer;
    private float attackTimer;

    public bool combatActive = false;

    private void SetEnemyRadarSpeed()
    {
        if (activeEnemy == null)
            return;

        EnemyRadarSettings settings =
            activeEnemy.GetComponent<EnemyRadarSettings>();

        if (settings != null)
        {
            rotationSpeed = settings.radarRotationSpeed;
        }
        else
        {
            Debug.LogWarning(
                "EnemyRadarSettings not found! Using default speed."
            );
        }
    }


    private void SetEnemyAttackSpeed()
    {
        if (activeEnemy == null)
            return;

        EnemyRadarSettings settings =
            activeEnemy.GetComponent<EnemyRadarSettings>();

        if (settings != null)
        {
            attackTravelTime = settings.attackTravelTime;

            Debug.Log(
                activeEnemy.name +
                " attack travel time: " +
                attackTravelTime
            );
        }
        else
        {
            Debug.LogWarning(
                "EnemyRadarSettings not found! Using default attack speed."
            );
        }
    }


    private void SetEnemySpawnFrequency()
    {
        if (activeEnemy == null)
            return;

        EnemyRadarSettings settings =
            activeEnemy.GetComponent<EnemyRadarSettings>();

        if (settings != null)
        {
            attackInterval = settings.attackInterval;
            weakPointInterval = settings.weakPointInterval;

            Debug.Log(activeEnemy.name +
                " Attack Interval: " + attackInterval);

            Debug.Log(activeEnemy.name +
                " Weak Point Interval: " + weakPointInterval);
        }
        else
        {
            Debug.LogWarning(
                "EnemyRadarSettings not found! Using default spawn frequency."
            );
        }
    }



    public void SetEnemy(RandomEnemySpawner spawner, GameObject _activeEnemy)
    {
        enemySpawner = spawner;
        activeEnemy = _activeEnemy;

        if (activeEnemy == null)
        {
            Debug.LogError("Active enemy is missing!");
            return;
        }

        // Apply this enemy's radar settings.
        SetEnemyRadarSpeed();
        SetEnemyAttackSpeed();
        SetEnemySpawnFrequency();

        enemy = activeEnemy.GetComponent<EnemyCombatHealth>();

        // Automatically connect the shared hit effect to this enemy.
        if (enemyHitEffect != null)
        {
            enemyHitEffect.SetTarget(activeEnemy);
        }

        if (enemy == null)
        {
            Debug.LogError("Active enemy is missing EnemyCombatHealth!");
            return;
        }

        enemy.spawner = spawner;
        enemy.currentHealth = enemy.maxHealth;

        Debug.Log("Radar connected to: " + activeEnemy.name);
        Debug.Log("Radar rotation speed: " + rotationSpeed);
    }


    void Update()
    {
        if (!combatActive)
            return;

        RotatePointer();
        SpawnTimers();
        UpdateDots();

        if (clickAction.WasPressedThisFrame())
        {
            TryHitDot();
        }
    }

    void RotatePointer()
    {
        pointerAngle += rotationSpeed * Time.deltaTime;
        pointerAngle = Mathf.Repeat(pointerAngle, 360f);

        radarPointer.localRotation =
            Quaternion.Euler(0f, 0f, -pointerAngle);
    }

    void SpawnTimers()
    {
        weakPointTimer += Time.deltaTime;
        attackTimer += Time.deltaTime;

        if (weakPointTimer >= weakPointInterval)
        {
            SpawnDot(false);
            weakPointTimer = 0f;
        }

        if (attackTimer >= attackInterval)
        {
            SpawnDot(true);
            attackTimer = 0f;
        }
    }

    void SpawnDot(bool isAttack)
    {
        GameObject prefab = isAttack
            ? attackPointPrefab
            : weakPointPrefab;

        float angle = Random.Range(0f, 360f);

        float radius = Random.Range(
            minimumSpawnRadius,
            maximumSpawnRadius
        );

        GameObject newDot = Instantiate(
            prefab,
            radarBlips
        );

        RadarDot dot = new RadarDot();

        dot.gameObject = newDot;
        dot.angle = angle;
        dot.radius = radius;
        dot.lifetime = weakPointLifetime;
        dot.travelTime = attackTravelTime;
        dot.initialTravelTime = attackTravelTime;
        dot.isAttack = isAttack;

        activeDots.Add(dot);

        UpdateDotPosition(dot);
    }

    void UpdateDots()
    {
        for (int i = activeDots.Count - 1; i >= 0; i--)
        {
            RadarDot dot = activeDots[i];

            if (dot.gameObject == null)
            {
                activeDots.RemoveAt(i);
                continue;
            }

            if (dot.isAttack)
            {
                dot.travelTime -= Time.deltaTime;

                float progress = Mathf.Clamp01(
                    1f - dot.travelTime / dot.initialTravelTime
                    );

                dot.radius = Mathf.Lerp(
                    radarRadius,
                    0f,
                    progress
                  );

                UpdateDotPosition(dot);

                if (dot.travelTime <= 0f)
                {
                    if (player != null)
                    {
                        Debug.Log("Attack reached player. Applying damage!");
                        PlayRadarSound(playerHitSound);

                        player.TakeDamage(attackDamage);
                    }
                    else
                    {
                        Debug.LogError("Player reference is missing in RadarCombatController!");
                    }

                    FadeAndRemoveDot(i);
                }
            }
            else
            {
                dot.lifetime -= Time.deltaTime;

                if (dot.lifetime <= 0f)
                {
                    FadeAndRemoveDot(i);
                }
            }
        }
    }

    void UpdateDotPosition(RadarDot dot)
    {
        float radians = dot.angle * Mathf.Deg2Rad;

        float x = Mathf.Sin(radians) * dot.radius;
        float y = Mathf.Cos(radians) * dot.radius;

        dot.gameObject.transform.localPosition =
            new Vector3(x, y, 0f);
    }


    void TryHitDot()
    {
        RadarDot bestDot = null;
        float smallestAngle = hitTolerance;

        foreach (RadarDot dot in activeDots)
        {
            float difference = Mathf.Abs(
                Mathf.DeltaAngle(pointerAngle, dot.angle)
            );

            if (difference <= smallestAngle)
            {
                smallestAngle = difference;
                bestDot = dot;
            }
        }

        if (bestDot == null)
        {
            Debug.Log("Miss!");
            PlayRadarSound(missSound);
            return;
        }

        if (bestDot.isAttack)
        {
            Debug.Log("Attack intercepted!");
            PlayRadarSound(attackInterceptSound);
        }
        else
        {
            Debug.Log("Weak point hit!");

            // Play this enemy's unique hit sound.
            if (enemy != null && enemy.currentHealth > 0)
            {
                PlayRadarSound(
                    enemy.HitSound,
                    enemy.HitSoundVolume
                );

                // Damage the enemy.
                enemy.TakeDamage(weakPointDamage);
            }

            // Play enemy tremble and color flash.
            if (enemyHitEffect != null)
            {
                enemyHitEffect.PlayHitEffect();
            }
        }

        int index = activeDots.IndexOf(bestDot);

        if (index >= 0)
        {
            GameObject hitBlip = bestDot.gameObject;

            activeDots.RemoveAt(index);

            BlipPopAnimation popAnimation =
                hitBlip.GetComponent<BlipPopAnimation>();

            if (popAnimation != null)
            {
                popAnimation.PlayPop();
            }
            else
            {
                Destroy(hitBlip);
            }
        }
    }


    void RemoveDot(int index)
    {
        if (index < 0 || index >= activeDots.Count)
            return;

        if (activeDots[index].gameObject != null)
        {
            Destroy(activeDots[index].gameObject);
        }

        activeDots.RemoveAt(index);
    }


    void FadeAndRemoveDot(int index)
    {
        if (index < 0 || index >= activeDots.Count)
            return;

        GameObject dotObject = activeDots[index].gameObject;

        // Remove it from active combat immediately.
        activeDots.RemoveAt(index);

        if (dotObject == null)
            return;

        BlipFadeOut fade = dotObject.GetComponent<BlipFadeOut>();

        if (fade != null)
        {
            fade.FadeOut();
        }
        else
        {
            Destroy(dotObject);
        }
    }


    public void StartCombat()
    {
        // Clean up the previous enemy's blips.
        ClearRadarBlips();

        // Reset only the spawn timers.
        weakPointTimer = 0f;
        attackTimer = 0f;

        // Start combat.
        combatActive = true;

        Debug.Log("Radar combat started!");
    }



    public void StopCombat()
    {
        combatActive = false;

        // Destroy all tracked blips.
        foreach (RadarDot dot in activeDots)
        {
            if (dot.gameObject != null)
            {
                Destroy(dot.gameObject);
            }
        }

        activeDots.Clear();

        // Clear leftover blips that are no longer in activeDots.
        if (radarBlips != null)
        {
            for (int i = radarBlips.childCount - 1; i >= 0; i--)
            {
                Destroy(radarBlips.GetChild(i).gameObject);
            }
        }

        Debug.Log("All radar blips cleared.");
    }


    private void ClearRadarBlips()
    {
        // Remove all old dot references.
        activeDots.Clear();

        // Destroy every remaining blip under the radar container.
        if (radarBlips != null)
        {
            for (int i = radarBlips.childCount - 1; i >= 0; i--)
            {
                Destroy(radarBlips.GetChild(i).gameObject);
            }
        }
    }

    private InputAction clickAction;

    void Awake()
    {
        clickAction = new InputAction(
            name: "RadarClick",
            type: InputActionType.Button,
            binding: "<Mouse>/leftButton"
        );
    }

    void OnEnable()
    {
        clickAction.Enable();
    }

    void OnDisable()
    {
        clickAction.Disable();
    }
}