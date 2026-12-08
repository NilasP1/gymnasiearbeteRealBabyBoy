
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor.Rendering.LookDev;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Animator))]
public class walkerAI : MonoBehaviour
{
    public Transform player;
    public CheckPlayerAgro checkPlayerAgro;
    public CarController carController;
    public float roamingRange = 10f;
    [SerializeField] private float ChaseSpeed;
    [SerializeField] private float RoamSpeed;
    [SerializeField] private bool isTouchingCar = false;
    [SerializeField] private float visionCheckInterval = 0.15f;
    [SerializeField] private float KillSpeed = 1.0f;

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
    private int nextAmbientSound = 0;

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
            if (p != null) player = p.transform;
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
        // Sound systems run independently of player detection
        HandleAmbientSounds();
        HandleFootsteps();

        if (player == null || checkPlayerAgro == null)
            return;

        if (!agent.isOnNavMesh) // maybe prone to error, remove if no work later
            return;

        if (isTouchingCar && carController._currentForwardSpeed >= KillSpeed)
        {
            Death(this.gameObject.transform);
            return; 
        }


        if (isTouchingCar)
        {
            agent.isStopped = true;
            agent.ResetPath();

            AttackCar();
            return;
        }
        else
        {
            agent.isStopped = false;
        }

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

        if (checkPlayerAgro.PlayerInAgroRange && canSeePlayer) // Is agitated and running towards player
        {
            agent.speed = ChaseSpeed;
            agent.SetDestination(player.position);

            if (!isRunning)
            {
                animator.SetTrigger("PlayRun");
                isRunning = true;
            }
        }
        else if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.5f) // Random roam, no aggro
        {
            agent.speed = RoamSpeed;

            Vector3 randomPoint = transform.position + Random.insideUnitSphere * roamingRange;

            if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, roamingRange, NavMesh.AllAreas))
                agent.SetDestination(hit.position);

            if (isRunning)
            {
                animator.SetTrigger("PlayWalk");
                isRunning = false;
            }
        }
    }

    public void Death(Transform currentTarget)
    {
        if (currentTarget == null)
            return;

        // create a clone of the zombie blod and play the system for one loop and then delete it
        ParticleSystem particle = Instantiate(
        ZombieDeathBlood,
        currentTarget.position,
        ZombieDeathBlood.transform.rotation
        );

        //create a clone of the scrap metal particles and set it to active and play the system for one loop and then delete it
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

        // Keep it independent of the target transform
        impact1.transform.SetParent(null);
        impact2.transform.SetParent(null);
        particle.transform.SetParent(null);
        scrapParticle.transform.SetParent(null);

        // Prevent looping
        var impact1Main = impact1.main;
        impact1Main.loop = false;

        var impact2Main = impact2.main;
        impact2Main.loop = false;

        var main = particle.main;
        main.loop = false;

        var scrapMain = scrapParticle.main;
        scrapMain.loop = false;

        // Play once
        impact1.Play();
        impact2.Play();
        particle.Play();
        scrapParticle.Play();

        // Destroy after the particle system has finished
        Destroy(impact1.gameObject, impact1Main.duration + impact1Main.startLifetime.constantMax);
        Destroy(impact2.gameObject, impact2Main.duration + impact2Main.startLifetime.constantMax);
        Destroy(particle.gameObject, main.duration + main.startLifetime.constantMax);
        Destroy(scrapParticle.gameObject, scrapMain.duration + scrapMain.startLifetime.constantMax);

        Destroy(currentTarget.gameObject);

        currentTarget = null;
    }

    public void AttackCar()
    {

    }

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
