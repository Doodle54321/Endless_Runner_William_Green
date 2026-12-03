using UnityEngine;

public class InfinitePlaneSpawner : MonoBehaviour
{
    [Header("Settings")]
    public float moveSpeed = 5f;
    public float planeWidth = 30.4f;
    public GameObject planePrefab;

    [Header("Spawn Position")]
    [Tooltip("The X position where this plane triggers the next one to spawn.")]
    public float spawnTriggerX = 0f;
    public float despawnX = -30.4f;

    private bool hasSpawned = false;

    void Update()
    {
        // 1. Move left continuously
        transform.Translate(Vector3.left * moveSpeed * Time.deltaTime, Space.World);

        // 2. Spawn the next plane when reaching the trigger point
        if (!hasSpawned && transform.position.x <= spawnTriggerX)
        {
            SpawnNext();
            hasSpawned = true;
        }

        // 3. Destroy off-screen plane to prevent lag
        if (transform.position.x <= despawnX)
        {
            Destroy(gameObject);
        }
    }

    void SpawnNext()
    {
        if (planePrefab != null)
        {
            // Calculate exact position right behind the current active plane
            Vector3 spawnPos = new Vector3(transform.position.x + (planeWidth * 2f), transform.position.y, transform.position.z);
            
            // Instantiate the new plane from the prefab
            GameObject newPlane = Instantiate(planePrefab, spawnPos, transform.rotation);

            // Pass all settings down to the newly spawned clone
            InfinitePlaneSpawner script = newPlane.GetComponent<InfinitePlaneSpawner>();
            if (script != null)
            {
                script.moveSpeed = this.moveSpeed;
                script.planeWidth = this.planeWidth;
                script.planePrefab = this.planePrefab;
                script.spawnTriggerX = this.spawnTriggerX;
                script.despawnX = this.despawnX;
            }
        }
    }
}