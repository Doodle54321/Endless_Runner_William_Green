using UnityEngine;

public class EndlessPlane : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Speed the plane moves to the left")]
    public float moveSpeed = 5f;

    [Tooltip("Exact width of your plane mesh (e.g. 30.4)")]
    public float planeWidth = 30.4f;

    [Tooltip("Drag your Plane Prefab here")]
    public GameObject planePrefab;

    [Header("Thresholds")]
    public float spawnTriggerX = 0f;
    public float despawnX = -30.4f;

    private bool hasSpawned = false;

    void Update()
    {
        // 1. Move left continuously
        transform.Translate(Vector3.left * moveSpeed * Time.deltaTime, Space.World);

        // 2. Spawn the next plane right behind this one when it hits the trigger point
        if (!hasSpawned && transform.position.x <= spawnTriggerX)
        {
            SpawnNext();
            hasSpawned = true;
        }

        // 3. Destroy when off-screen to prevent lag
        if (transform.position.x <= despawnX)
        {
            Destroy(gameObject);
        }
    }

    void SpawnNext()
    {
        if (planePrefab != null)
        {
            // Spawn exactly one plane width to the right with zero gap
            Vector3 spawnPos = new Vector3(transform.position.x + planeWidth, transform.position.y, transform.position.z);
            Instantiate(planePrefab, spawnPos, transform.rotation);
        }
    }
}