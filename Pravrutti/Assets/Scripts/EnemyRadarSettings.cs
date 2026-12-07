
using UnityEngine;

public class EnemyRadarSettings : MonoBehaviour
{
    [Header("Radar Settings")]
    public float radarRotationSpeed = 180f;

    [Header("Incoming Attack Settings")]
    public float attackTravelTime = 6f;
    public float attackInterval = 5f;

    [Header("Weak Point / Dodge Settings")]
    public float weakPointInterval = 3f;
}
