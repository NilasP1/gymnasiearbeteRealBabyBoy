
using UnityEngine;

public class BodyPlacement : MonoBehaviour
{
    [Header("Body Settings")]
    public Transform Bodylocation;
    public float BodyDistanceFromGround = 1.0f;

    [Header("Ground Detection")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckInterval = 0.1f;
    [SerializeField] private float groundCheckDistance = 10f;
    [SerializeField] private float rayStartHeight = 2f;

    [Header("Movement")]
    [SerializeField] private float smoothSpeed = 8f;

    private float groundCheckTimer;
    private float targetY;
    private float verticalVelocity;

    private void Start()
    {
        if (Bodylocation != null)
            targetY = Bodylocation.position.y;
    }

    private void Update()
    {
        if (Bodylocation == null)
            return;

        // Check ground periodically
        groundCheckTimer -= Time.deltaTime;

        if (groundCheckTimer <= 0f)
        {
            groundCheckTimer = groundCheckInterval;
            CheckGround();
        }

        // Smoothly move towards detected ground height
        float newY = Mathf.SmoothDamp(
            Bodylocation.position.y,
            targetY,
            ref verticalVelocity,
            1f / smoothSpeed
        );

        Bodylocation.position = new Vector3(
            Bodylocation.position.x,
            newY,
            Bodylocation.position.z
        );
    }

    private void CheckGround()
    {
        Vector3 rayOrigin =
            Bodylocation.position + Vector3.up * rayStartHeight;

        if (Physics.Raycast(
            rayOrigin,
            Vector3.down,
            out RaycastHit hit,
            groundCheckDistance,
            groundLayer,
            QueryTriggerInteraction.Ignore))
        {
            targetY = hit.point.y + BodyDistanceFromGround;

        }
    }
}
