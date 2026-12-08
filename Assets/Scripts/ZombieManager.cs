
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ZombieManager : MonoBehaviour
{
    [Header("Spawn Settings")]
    public float circleRadius = 10f;
    public Transform player;
    public int spawnPointCount = 8;
    public float SpawnHeightAboveGround = 2f;

    [Header("Raycast Settings")]
    public float horizontalRayHeight = 1.5f;
    public float groundRayHeight = 50f;
    public float groundRayDistance = 100f;
    public float playerMoveThreshold = 0.1f;

    [Header("Zombie Settings")]
    public List<GameObject> Zombies = new List<GameObject>();

    public int CurrentzombieCount = 0;
    public int MaxZombieCount = 15;
    public float ZombieDespawnRadius = 30f;
    public GameObject zombiePrefab;

    [Header("Spawn Timing")]
    public float zombieSpawnInterval = 2f;
    public float despawnCheckInterval = 0.5f;
    public float navMeshSampleDistance = 2f;

    private List<Transform> SpawnPoints = new List<Transform>();

    public int currentSpawnPointIndex = 0;

    private Vector3 lastPlayerPosition;

    private float zombieSpawnTimer;
    private float despawnTimer;

    void Start()
    {
        CreateSpawnPoints();

        if (player != null)
        {
            lastPlayerPosition = player.position;
            UpdateSpawnPoints();
        }

        zombieSpawnTimer = 0f;
        despawnTimer = 0f;

        CurrentzombieCount = Zombies.Count;
    }

    void Update()
    {
        // Update spawn points whenever the player moves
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

        // Spawn zombies
        zombieSpawnTimer -= Time.deltaTime;

        if (zombieSpawnTimer <= 0f &&
            Zombies.Count < MaxZombieCount)
        {
            SpawnZombie();
            zombieSpawnTimer = zombieSpawnInterval;
        }

        // Despawn distant zombies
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

                    if (zombie == null)
                    {
                        Zombies.RemoveAt(i);
                        continue;
                    }

                    float distanceSqr =
                        (zombie.transform.position - player.position).sqrMagnitude;

                    if (distanceSqr > despawnDistanceSqr)
                    {
                        Zombies.RemoveAt(i);
                        Destroy(zombie);
                    }
                }
            }
            else
            {
                Zombies.RemoveAll(zombie => zombie == null);
            }

            CurrentzombieCount = Zombies.Count;
        }
    }

    // Create spawn point objects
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

    // Find the first collider hit, ignoring the player
    bool GetFirstValidHit(
        Vector3 origin,
        Vector3 direction,
        float distance,
        out RaycastHit result)
    {
        RaycastHit[] hits = Physics.RaycastAll(
            origin,
            direction,
            distance,
            ~0,
            QueryTriggerInteraction.Collide
        );

        System.Array.Sort(
            hits,
            (a, b) => a.distance.CompareTo(b.distance)
        );

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider == null)
                continue;

            // Ignore the player and its children
            if (hit.transform == player ||
                hit.transform.IsChildOf(player))
            {
                continue;
            }

            result = hit;
            return true;
        }

        result = default;
        return false;
    }

    // Update every spawn point using two raycasts


    void UpdateSpawnPoints()
    {
        if (player == null || SpawnPoints.Count == 0)
            return;

        Vector3 center = player.position;
        int count = SpawnPoints.Count;

        for (int i = 0; i < count; i++)
        {
            Transform spawnPoint = SpawnPoints[i];

            if (spawnPoint == null)
                continue;

            // Even angular distribution
            float angle = i * (360f / count);

            Vector3 direction =
                Quaternion.Euler(0f, angle, 0f) * Vector3.forward;

            Vector3 horizontalOrigin =
                center + Vector3.up * horizontalRayHeight;

            float distance = circleRadius;

            // Find obstacle distance
            if (GetFirstValidHit(
                horizontalOrigin,
                direction,
                circleRadius,
                out RaycastHit horizontalHit))
            {
                distance = Mathf.Clamp(
                    horizontalHit.distance - 0.2f,
                    0.5f,
                    circleRadius
                );
            }

            // Calculate a NEW position every update
            Vector3 candidate = center + direction * distance;

            // Default position if no ground is found
            Vector3 newPosition =
                candidate + Vector3.up * SpawnHeightAboveGround;

            Vector3 groundOrigin =
                candidate + Vector3.up * groundRayHeight;

            // Find ground
            if (GetFirstValidHit(
                groundOrigin,
                Vector3.down,
                groundRayDistance,
                out RaycastHit groundHit))
            {
                newPosition =
                    groundHit.point +
                    Vector3.up * SpawnHeightAboveGround;
            }

            // ALWAYS MOVE THE SPAWN POINT
            spawnPoint.position = newPosition;

            // Debug
            Debug.DrawRay(
                horizontalOrigin,
                direction * circleRadius,
                Color.blue,
                0.2f
            );

            Debug.DrawRay(
                groundOrigin,
                Vector3.down * groundRayDistance,
                Color.yellow,
                0.2f
            );

            Debug.DrawLine(
                center,
                newPosition,
                Color.green,
                0.2f
            );
        }
    }



    // Draw spawn points in editor
    void OnDrawGizmos()
    {
        if (SpawnPoints != null)
        {
            foreach (Transform point in SpawnPoints)
            {
                if (point == null)
                    continue;

                Gizmos.color = Color.green;
                Gizmos.DrawSphere(point.position, 0.4f);
                Gizmos.DrawWireSphere(point.position, 0.6f);

                if (player != null)
                {
                    Gizmos.DrawLine(
                        player.position,
                        point.position
                    );
                }
            }
        }

        if (player != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(
                player.position,
                circleRadius
            );
        }
    }

    // Spawn zombie at next spawn point
    public void SpawnZombie()
    {
        if (SpawnPoints.Count == 0) return;
        if (zombiePrefab == null) return;
        if (player == null) return;
        if (Zombies.Count >= MaxZombieCount) return;

        currentSpawnPointIndex %= SpawnPoints.Count;

        Transform spawnPoint =
            SpawnPoints[currentSpawnPointIndex];

        currentSpawnPointIndex =
            (currentSpawnPointIndex + 1) % SpawnPoints.Count;

        if (spawnPoint == null)
            return;

        // Find nearby NavMesh position
        if (!NavMesh.SamplePosition(
            spawnPoint.position,
            out NavMeshHit navHit,
            navMeshSampleDistance,
            NavMesh.AllAreas))
        {
            return;
        }

        GameObject newZombie = Instantiate(
            zombiePrefab,
            navHit.position,
            Quaternion.identity
        );

        // Assign player reference to zombie AI
        walkerAI walker =
            newZombie.GetComponent<walkerAI>();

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

        CurrentzombieCount = Zombies.Count;
    }
}
