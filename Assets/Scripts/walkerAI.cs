
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Animator))]
public class walkerAI : MonoBehaviour
{
    public Transform player;
    public CheckPlayerAgro checkPlayerAgro;
    public CarController carController;
    public PlayerHealth playerHealth;
    public CarHealth carHealth;

    public float roamingRange = 10f;

    [SerializeField] private float ChaseSpeed;
    [SerializeField] private float RoamSpeed;
    [SerializeField] private bool isTouchingCar = false;
    [SerializeField] private float visionCheckInterval = 0.15f;
    [SerializeField] private float KillSpeed = 1.0f;

    // PLAYER ATTACK
    [Header("Player Attack")]
    [SerializeField] private float attackRange = 1.8f;
    [SerializeField] private float attackAnimationDuration = 1.0f;
    [SerializeField] private float AttackDamagePlayer = 1.0f;
    [SerializeField] private float AttackDamageCar = 1.0f;

    private bool isAttacking = false;
    private float attackTimer = 0f;

    public ParticleSystem ZombieDeathBlood;
    public ParticleSystem ScrapMetalParticles;
    public ParticleSystem ZombieDeathImpact1;
    public ParticleSystem ZombieDeathImpact2;

    private float visionTimer;
    private bool canSeePlayer;
    private bool isRunning;

    private NavMeshAgent agent;
    private Animator animator;

    // AMBIENT SOUNDS
    [Header("Ambient Sounds")]
    public AudioSource ambientSource;
    public List<AudioClip> ambientSounds = new List<AudioClip>();

    public float minAmbientInterval = 3f;
    public float maxAmbientInterval = 8f;

    private float ambientTimer;

    // FOOTSTEP SOUNDS
    [Header("Footstep Sounds")]
    public AudioSource footstepSource;
    public AudioClip footstepSound1;
    public AudioClip footstepSound2;

    public float footstepInterval = 0.5f;

    private float footstepTimer;
    private bool playFirstFootstep = true;


    void Start()
    {
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();

        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");

            if (p != null)
                player = p.transform;
        }

        if (checkPlayerAgro == null)
            checkPlayerAgro = GetComponentInChildren<CheckPlayerAgro>();

        ambientTimer = Random.Range(
            minAmbientInterval,
            maxAmbientInterval
        );

        footstepTimer = footstepInterval;
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("EnemyStop"))
        {
            Debug.Log("Touched Car " + other.name);
            isTouchingCar = true;
        }
    }


    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("EnemyStop"))
        {
            Debug.Log("Exited car touch");
            isTouchingCar = false;
        }
    }


    void Update()
    {
        HandleAmbientSounds();
        HandleFootsteps();

        if (player == null || checkPlayerAgro == null)
            return;

        if (!agent.isOnNavMesh)
            return;

        // CAR DEATH
        if (isTouchingCar && carController != null &&
            carController._currentForwardSpeed >= KillSpeed)
        {
            Death(transform);
            return;
        }

        // CAR ATTACK
        if (isTouchingCar)
        {
            agent.isStopped = true;
            agent.ResetPath();

            AttackCar();
            return;
        }

        // PLAYER VISIBILITY
        if (checkPlayerAgro.PlayerInAgroRange)
        {
            visionTimer -= Time.deltaTime;

            if (visionTimer <= 0f)
            {
                canSeePlayer = CanSeePlayer();
                visionTimer = visionCheckInterval;
            }
        }
        else
        {
            canSeePlayer = false;
        }


        // PLAYER AGRO
        if (checkPlayerAgro.PlayerInAgroRange)
        {
            float distanceToPlayer = Vector3.Distance(
                transform.position,
                player.position
            );

            // ATTACK PLAYER
            if (distanceToPlayer <= attackRange)
            {
                agent.isStopped = true;
                agent.ResetPath();

                // Stop running animation
                if (isRunning)
                {
                    animator.SetTrigger("PlayWalk");
                    isRunning = false;
                }

                // Attack timer
                if (isAttacking)
                {
                    attackTimer -= Time.deltaTime;

                    if (attackTimer <= 0f)
                    {
                        isAttacking = false;
                    }
                }

                // Start another attack
                if (!isAttacking)
                {
                    isAttacking = true;
                    attackTimer = attackAnimationDuration;

                    AttackPlayer();
                }

                return;
            }

            // CHASE PLAYER
            if (canSeePlayer)
            {
                isAttacking = false;
                attackTimer = 0f;

                agent.isStopped = false;
                agent.speed = ChaseSpeed;
                agent.SetDestination(player.position);

                if (!isRunning)
                {
                    animator.SetTrigger("PlayRun");
                    isRunning = true;
                }

                return;
            }

            // Player nearby but not visible.
            // Don't roam.
            return;
        }


        // PLAYER OUTSIDE AGRO RANGE
        isAttacking = false;
        attackTimer = 0f;

        // ROAMING
        if (!agent.pathPending &&
            agent.remainingDistance <= agent.stoppingDistance + 0.5f)
        {
            agent.isStopped = false;
            agent.speed = RoamSpeed;

            Vector3 randomPoint = transform.position +
                Random.insideUnitSphere * roamingRange;

            if (NavMesh.SamplePosition(
                randomPoint,
                out NavMeshHit hit,
                roamingRange,
                NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
            }

            if (isRunning)
            {
                animator.SetTrigger("PlayWalk");
                isRunning = false;
            }
        }
    }


    // PLAYER ATTACK
    public void AttackPlayer()
    {
        if (playerHealth != null)
        {
            playerHealth.PlayerTakeDamage(AttackDamagePlayer);
        }

        animator.SetTrigger("PlayAttack");
    }


    // CAR ATTACK
    public void AttackCar()
    {
        if (carHealth != null)
        {
            carHealth.CarTakeDamage(AttackDamageCar);
        }

        animator.SetTrigger("PlayAttack");
    }


    // DEATH
    public void Death(Transform currentTarget)
    {
        if (currentTarget == null)
            return;

        ParticleSystem particle = Instantiate(
            ZombieDeathBlood,
            currentTarget.position,
            ZombieDeathBlood.transform.rotation
        );

        ParticleSystem scrapParticle = Instantiate(
            ScrapMetalParticles,
            currentTarget.position,
            ScrapMetalParticles.transform.rotation
        );

        ParticleSystem impact1 = Instantiate(
            ZombieDeathImpact1,
            currentTarget.position,
            ZombieDeathImpact1.transform.rotation
        );

        ParticleSystem impact2 = Instantiate(
            ZombieDeathImpact2,
            currentTarget.position,
            ZombieDeathImpact2.transform.rotation
        );

        impact1.gameObject.SetActive(true);
        impact2.gameObject.SetActive(true);
        particle.gameObject.SetActive(true);
        scrapParticle.gameObject.SetActive(true);

        impact1.transform.SetParent(null);
        impact2.transform.SetParent(null);
        particle.transform.SetParent(null);
        scrapParticle.transform.SetParent(null);

        var impact1Main = impact1.main;
        impact1Main.loop = false;

        var impact2Main = impact2.main;
        impact2Main.loop = false;

        var main = particle.main;
        main.loop = false;

        var scrapMain = scrapParticle.main;
        scrapMain.loop = false;

        impact1.Play();
        impact2.Play();
        particle.Play();
        scrapParticle.Play();

        Destroy(impact1.gameObject,
            impact1Main.duration + impact1Main.startLifetime.constantMax);

        Destroy(impact2.gameObject,
            impact2Main.duration + impact2Main.startLifetime.constantMax);

        Destroy(particle.gameObject,
            main.duration + main.startLifetime.constantMax);

        Destroy(scrapParticle.gameObject,
            scrapMain.duration + scrapMain.startLifetime.constantMax);

        Destroy(currentTarget.gameObject);
    }


    // LINE OF SIGHT
    bool CanSeePlayer()
    {
        Vector3 dir = player.position - transform.position;

        if (Physics.Raycast(
            transform.position,
            dir.normalized,
            out RaycastHit hit,
            dir.magnitude,
            ~0,
            QueryTriggerInteraction.Ignore))
        {
            if (hit.collider.transform.IsChildOf(transform))
                return false;

            return hit.collider.transform.root.CompareTag("Player")
                || hit.collider.CompareTag("Player");
        }

        return false;
    }


    // AMBIENT SOUND SYSTEM
    void HandleAmbientSounds()
    {
        if (ambientSource == null || ambientSounds.Count == 0)
            return;

        ambientTimer -= Time.deltaTime;

        if (ambientTimer <= 0f)
        {
            PlayAmbientSound();

            ambientTimer = Random.Range(
                minAmbientInterval,
                maxAmbientInterval
            );
        }
    }


    void PlayAmbientSound()
    {
        if (ambientSource == null || ambientSource.isPlaying)
            return;

        if (ambientSounds == null || ambientSounds.Count == 0)
            return;

        AudioClip clip = ambientSounds[
            Random.Range(0, ambientSounds.Count)
        ];

        if (clip == null)
            return;

        ambientSource.PlayOneShot(clip);
    }


    // FOOTSTEP SOUND SYSTEM
    void HandleFootsteps()
    {
        if (footstepSource == null || agent == null)
            return;

        if (agent.velocity.magnitude > 0.1f)
        {
            footstepTimer -= Time.deltaTime;

            if (footstepTimer <= 0f)
            {
                PlayFootstep();
                footstepTimer = footstepInterval;
            }
        }
        else
        {
            footstepTimer = footstepInterval;
        }
    }


    void PlayFootstep()
    {
        AudioClip clip = playFirstFootstep
            ? footstepSound1
            : footstepSound2;

        if (clip != null)
            footstepSource.PlayOneShot(clip);

        playFirstFootstep = !playFirstFootstep;
    }
}
