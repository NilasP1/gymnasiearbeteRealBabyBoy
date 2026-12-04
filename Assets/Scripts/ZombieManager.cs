
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ZombieManager : MonoBehaviour
{
    [Header("Spawn Settings")]
    public float circleRadius = 10f;
    public Transform player;

    public LayerMask groundLayer;
    public float groundRayHeight = 50f;
    public float groundRayDistance = 100f;
    public float SpawnHeightAboveGround = 2f;
    public float navMeshSampleDistance = 2f;

    public int currentSpawnPointIndex = 0;
    public int spawnPointCount = 8;

    private List<Transform> SpawnPoints = new List<Transform>();

    [Header("Zombie Settings")]
    public List<GameObject> Zombies = new List<GameObject>();

    public int CurrentzombieCount = 0;
    public int MaxZombieCount = 15;
    public float ZombieDespawnRadius = 30f;
    public GameObject zombiePrefab;

    [Header("Performance Settings")]

    [Tooltip("How often spawn point updates are checked.")]
    [SerializeField] private float spawnPointUpdateInterval = 0.2f;

    [Tooltip("Player must move this far before spawn points update.")]
    [SerializeField] private float playerMoveThreshold = 1f;

    [Tooltip("Time between zombie spawn attempts.")]
    [SerializeField] private float zombieSpawnInterval = 2f;

    [Tooltip("How often zombie despawn distances are checked.")]
    [SerializeField] private float despawnCheckInterval = 0.5f;

    private float spawnPointTimer;
    private float zombieSpawnTimer;
    private float despawnTimer;

    private Vector3 lastPlayerPosition;

    void Start()
    {
        CreateSpawnPoints();

        if (player != null)
        {
            lastPlayerPosition = player.position;

            // Initial positioning of spawn points
            UpdateSpawnPoints();
        }

        // Start timers
        spawnPointTimer = spawnPointUpdateInterval;
        zombieSpawnTimer = 0f;
        despawnTimer = 0f;

        CurrentzombieCount = Zombies.Count;
    }

    void Update()
    {
        // --------------------------------
        // UPDATE SPAWN POINTS
        // --------------------------------

        spawnPointTimer -= Time.deltaTime;

        if (spawnPointTimer <= 0f)
        {
            spawnPointTimer = spawnPointUpdateInterval;

            if (player != null)
            {
                float movedDistance =
                    (player.position - lastPlayerPosition).sqrMagnitude;

                float thresholdSqr =
                    playerMoveThreshold * playerMoveThreshold;

                if (movedDistance >= thresholdSqr)
                {
                    UpdateSpawnPoints();
                    lastPlayerPosition = player.position;
                }
            }
        }

        // --------------------------------
        // ZOMBIE SPAWNING
        // --------------------------------

        zombieSpawnTimer -= Time.deltaTime;

        if (zombieSpawnTimer <= 0f &&
            Zombies.Count < MaxZombieCount)
        {
            SpawnZombie();

            zombieSpawnTimer = zombieSpawnInterval;
        }

        // --------------------------------
        // ZOMBIE DESPAWNING
        // --------------------------------

        despawnTimer -= Time.deltaTime;

        if (despawnTimer <= 0f)
        {
            despawnTimer = despawnCheckInterval;

            if (player != null)
            {
                float despawnDistanceSqr =
                    ZombieDespawnRadius * ZombieDespawnRadius;

                for (int i = Zombies.Count - 1; i >= 0; i--)
                {
                    GameObject zombie = Zombies[i];

                    // Remove destroyed zombies
                    if (zombie == null)
                    {
                        Zombies.RemoveAt(i);
                        continue;
                    }

                    float distanceSqr =
                        (zombie.transform.position - player.position).sqrMagnitude;

                    // Despawn zombies too far away
                    if (distanceSqr > despawnDistanceSqr)
                    {
                        Zombies.RemoveAt(i);
                        Destroy(zombie);
                    }
                }
            }
            else
            {
                // Remove destroyed zombies even without a player
                Zombies.RemoveAll(zombie => zombie == null);
            }

            CurrentzombieCount = Zombies.Count;
        }
    }

    // --------------------------------
    // CREATE SPAWN POINTS
    // --------------------------------

    void CreateSpawnPoints()
    {
        SpawnPoints.Clear();

        for (int i = 0; i < spawnPointCount; i++)
        {
            GameObject spawnPoint = new GameObject(
                "ZombieSpawnPoint_" + i
            );

            spawnPoint.transform.SetParent(transform);

            SpawnPoints.Add(spawnPoint.transform);
        }

        currentSpawnPointIndex = 0;
    }

    // --------------------------------
    // UPDATE SPAWN POINT POSITIONS
    // --------------------------------

    void UpdateSpawnPoints()
    {
        if (player == null || SpawnPoints.Count == 0)
            return;

        int count = SpawnPoints.Count;

        Vector3 playerPosition = player.position;

        Vector3 rayOrigin =
            playerPosition + Vector3.up;

        for (int i = 0; i < count; i++)
        {
            Transform spawnPoint = SpawnPoints[i];

            if (spawnPoint == null)
                continue;

            float angle = (360f / count) * i;
            float radians = angle * Mathf.Deg2Rad;

            Vector3 direction = new Vector3(
                Mathf.Cos(radians),
                0f,
                Mathf.Sin(radians)
            );

            Vector3 position;

            // Check for obstacles around the player
            if (Physics.Raycast(
                rayOrigin,
                direction,
                out RaycastHit obstacleHit,
                circleRadius,
                groundLayer))
            {
                position = obstacleHit.point - direction;
            }
            else
            {
                position = playerPosition + direction * circleRadius;
            }

            // Find ground beneath the spawn point
            Vector3 groundRayOrigin =
                position + Vector3.up * groundRayHeight;

            if (Physics.Raycast(
                groundRayOrigin,
                Vector3.down,
                out RaycastHit groundHit,
                groundRayDistance,
                groundLayer))
            {
                position.y =
                    groundHit.point.y + SpawnHeightAboveGround;
            }

            spawnPoint.position = position;
        }
    }

    // --------------------------------
    // SPAWN ZOMBIE
    // --------------------------------

    public void SpawnZombie()
    {
        if (SpawnPoints.Count == 0)
            return;

        if (zombiePrefab == null)
            return;

        if (player == null)
            return;

        if (Zombies.Count >= MaxZombieCount)
            return;

        currentSpawnPointIndex %= SpawnPoints.Count;

        Transform spawnPoint = SpawnPoints[currentSpawnPointIndex];

        currentSpawnPointIndex =
            (currentSpawnPointIndex + 1) % SpawnPoints.Count;

        if (spawnPoint == null)
            return;

        // Find a valid NavMesh position
        if (!NavMesh.SamplePosition(
            spawnPoint.position,
            out NavMeshHit navHit,
            navMeshSampleDistance,
            NavMesh.AllAreas))
        {
            return;
        }

        // Instantiate zombie
        GameObject newZombie = Instantiate(
            zombiePrefab,
            navHit.position,
            Quaternion.identity
        );

        // Assign player reference
        walkerAI walker = newZombie.GetComponent<walkerAI>();

        if (walker != null)
        {
            walker.player = player;

            if (walker.checkPlayerAgro == null)
            {
                walker.checkPlayerAgro =
                    newZombie.GetComponentInChildren<CheckPlayerAgro>();
            }
        }

        Zombies.Add(newZombie);

        CurrentzombieCount++;
    }
}
