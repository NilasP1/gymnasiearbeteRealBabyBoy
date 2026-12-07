
using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class SpiderAI : MonoBehaviour
{
    [Header("AI")]
    public Transform player;
    public float detectionRange = 15f;
    public float attackRange = 3f;
    public float chaseSpeed = 4f;

    [Header("Attack")]
    public float attackCooldown = 2.5f;
    public float raiseDuration = 0.4f;
    public float smashDuration = 0.15f;
    public float recoveryDuration = 0.4f;
    public float pauseAtTop = 0.15f;
    public ParticleSystem slamEffect;

    [Header("Slam Position")]
    public float heightAbovePlayer = 2f;
    public float slamHeight = 0.15f;

    [Header("References")]
    public StepLogic stepLogic;

    private NavMeshAgent agent;

    private bool isAttacking = false;
    private float nextAttackTime = 0f;

    private Transform attackingLeg;
    private Vector3 originalLocalPosition;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (stepLogic == null)
            stepLogic = GetComponent<StepLogic>();
    }

    private void Update()
    {
        if (player == null || isAttacking)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance <= attackRange)
        {
            if (Time.time >= nextAttackTime)
            {
                nextAttackTime = Time.time + attackCooldown;
                StartCoroutine(Attack());
            }
        }
        else if (distance <= detectionRange)
        {
            Chase();
        }
        else
        {
            Idle();
        }
    }

    private void Idle()
    {
        if (agent != null)
            agent.isStopped = true;
    }

    private void Chase()
    {
        if (agent == null)
            return;

        agent.isStopped = false;
        agent.speed = chaseSpeed;
        agent.SetDestination(player.position);
    }

    private IEnumerator Attack()
    {
        isAttacking = true;

        if (agent != null)
            agent.isStopped = true;

        if (stepLogic != null)
            stepLogic.IsGrabbing = true;

        yield return StartCoroutine(SlamAttack());

        if (stepLogic != null)
            stepLogic.IsGrabbing = false;

        isAttacking = false;
    }

    private IEnumerator SlamAttack()
    {
        if (stepLogic == null || player == null)
            yield break;

        List<Transform> availableLegs = new List<Transform>();

        foreach (GameObject leg in stepLogic.StepTargetPoints)
        {
            if (leg != null)
                availableLegs.Add(leg.transform);
        }

        if (availableLegs.Count == 0)
            yield break;

        // Find the closest leg to the player.
        availableLegs.Sort((a, b) =>
        {
            float distanceA = Vector3.Distance(
                a.position,
                player.position
            );

            float distanceB = Vector3.Distance(
                b.position,
                player.position
            );

            return distanceA.CompareTo(distanceB);
        });

        attackingLeg = availableLegs[0];

        // Save its original position relative to the spider.
        originalLocalPosition = transform.InverseTransformPoint(
            attackingLeg.position
        );

        Vector3 startPosition = attackingLeg.position;

        // Position above the player.
        Vector3 raisedPosition = player.position +
            Vector3.up * heightAbovePlayer;

        // Position near the ground above the player.
        Vector3 slamPosition = player.position +
            Vector3.up * slamHeight;

        // RAISE LEG
        yield return MoveLeg(
            startPosition,
            raisedPosition,
            raiseDuration
        );

        // Pause before the attack.
        yield return new WaitForSeconds(pauseAtTop);

        // SMASH DOWN
        yield return MoveLeg(
            raisedPosition,
            slamPosition,
            smashDuration
        );

        ParticleSystem particleSlamEffect = Instantiate(
            slamEffect,
            slamPosition,
            Quaternion.identity
        );

        particleSlamEffect.gameObject.SetActive(true);

        particleSlamEffect.transform.SetParent(null);

        var mainModule = particleSlamEffect.main;
        mainModule.loop = false;

        particleSlamEffect.Play();

        Destroy(
            particleSlamEffect.gameObject,
            particleSlamEffect.main.duration + particleSlamEffect.main.startLifetime.constantMax
        );

        // Briefly hold the impact position.
        yield return new WaitForSeconds(0.1f);

        // RETURN TO ORIGINAL POSITION.
        Vector3 returnPosition = transform.TransformPoint(
            originalLocalPosition
        );

        yield return MoveLeg(
            attackingLeg.position,
            returnPosition,
            recoveryDuration
        );

        attackingLeg = null;
    }

    private IEnumerator MoveLeg(
        Vector3 startPosition,
        Vector3 endPosition,
        float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            if (attackingLeg == null)
                yield break;

            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / Mathf.Max(0.01f, duration)
            );

            // Smooth movement.
            t = Mathf.SmoothStep(0f, 1f, t);

            attackingLeg.position = Vector3.Lerp(
                startPosition,
                endPosition,
                t
            );

            yield return null;
        }

        if (attackingLeg != null)
            attackingLeg.position = endPosition;
    }
}
