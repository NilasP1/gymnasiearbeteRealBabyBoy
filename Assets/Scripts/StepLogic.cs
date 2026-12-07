
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public class StepLogic : MonoBehaviour
{
    [Header("Leg References")]
    public List<GameObject> StepTargetPoints = new List<GameObject>();
    public List<GameObject> FeetColliders = new List<GameObject>();

    [Header("Ground Detection")]
    public float RaycastDistanceFromFeet = 2f;
    public LayerMask IgnoreFeet;

    [Header("Step Settings")]
    [SerializeField] private float duration = 0.4f;
    [SerializeField] private float waveHeight = 0.5f;
    [SerializeField] private float stepDistance = 0.5f;
    [SerializeField] private float groupDelay = 0.1f;
    public bool IsGrabbing = false;

    [Header("Emergency Step")]
    [SerializeField] private float emergencyStepDistance = 1.5f;

    [Header("Movement")]
    [SerializeField] private float minimumMovementSpeed = 0.1f;

    [Header("Tripod Groups")]
    [SerializeField]
    private int[] legGroups =
    {
        0, 1, 0, 1, 1, 0, 1, 0
    };

    private List<bool> isLerping = new List<bool>();

    private Dictionary<GameObject, Vector3> hits = new();

    private NavMeshAgent agent;

    private int activeGroup = 0;

    private bool switchingGroups = false;

    private float lastGroupSwitchTime;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (StepTargetPoints.Count != FeetColliders.Count)
        {
            Debug.LogError(
                "StepTargetPoints and FeetColliders must have the same number of elements!"
            );

            enabled = false;
            return;
        }

        if (legGroups.Length != StepTargetPoints.Count)
        {
            Debug.LogError(
                "You need one tripod group per leg!"
            );

            enabled = false;
            return;
        }

        for (int i = 0; i < StepTargetPoints.Count; i++)
        {
            isLerping.Add(false);
        }

        lastGroupSwitchTime = Time.time;
    }

    private void Update()
    {
        if (IsGrabbing)
            return;

        // Check spider movement speed
        float movementSpeed = agent != null
            ? agent.velocity.magnitude
            : 0f;

        // Don't step when stationary
        if (movementSpeed < minimumMovementSpeed)
            return;

        // Switch groups when all legs have finished
        if (!switchingGroups && !isLerping.Any(x => x))
        {
            if (Time.time - lastGroupSwitchTime >= groupDelay)
            {
                StartCoroutine(SwitchGroups());
            }
        }

        for (int i = 0; i < StepTargetPoints.Count; i++)
        {
            if (isLerping[i])
                continue;

            GameObject targetPoint = StepTargetPoints[i];

            Vector3 targetPosition = targetPoint.transform.position;
            Vector3 footPosition = FeetColliders[i].transform.position;

            // Calculate horizontal distance only
            Vector2 flatTarget = new Vector2(
                targetPosition.x,
                targetPosition.z
            );

            Vector2 flatFoot = new Vector2(
                footPosition.x,
                footPosition.z
            );

            float distance = Vector2.Distance(
                flatTarget,
                flatFoot
            );

            // Normal tripod stepping
            bool normalStep =
                legGroups[i] == activeGroup &&
                distance > stepDistance;

            // Emergency stepping overrides tripod groups
            bool emergencyStep =
                distance >= emergencyStepDistance;

            if (normalStep || emergencyStep)
            {
                Vector3 rayOrigin =
                    footPosition +
                    Vector3.up * RaycastDistanceFromFeet;

                if (Physics.Raycast(
                    rayOrigin,
                    Vector3.down,
                    out RaycastHit groundHit,
                    RaycastDistanceFromFeet * 2f,
                    IgnoreFeet))
                {
                    Debug.DrawLine(
                        rayOrigin,
                        groundHit.point,
                        emergencyStep ? Color.red : Color.green
                    );

                    hits[FeetColliders[i]] = groundHit.point;

                    StartCoroutine(WaveLerp(
                        targetPoint.transform,
                        groundHit.point,
                        i
                    ));
                }
            }
        }
    }

    private IEnumerator SwitchGroups()
    {
        switchingGroups = true;

        yield return new WaitForSeconds(groupDelay);

        activeGroup = 1 - activeGroup;

        lastGroupSwitchTime = Time.time;

        switchingGroups = false;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;

        foreach (var hit in hits.Values)
        {
            Gizmos.DrawSphere(hit, 0.1f);
        }
    }

    public IEnumerator WaveLerp(
        Transform target,
        Vector3 finishPos,
        int index)
    {
        Vector3 startPos = target.position;

        float elapsed = 0f;

        isLerping[index] = true;

        while (elapsed < duration)
        {
            if(IsGrabbing)
            {
                isLerping[index] = false;
                yield break;
            }

            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);

            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            Vector3 pos = Vector3.Lerp(
                startPos,
                finishPos,
                smoothT
            );

            float lift =
                Mathf.Sin(t * Mathf.PI) * waveHeight;

            pos.y += lift;

            target.position = pos;

            yield return null;
        }

        target.position = finishPos;

        isLerping[index] = false;
    }
}
