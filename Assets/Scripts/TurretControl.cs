using System.Collections;
using UnityEngine;
using TMPro;

public class TurretControl : MonoBehaviour
{
    public ZombieManager ZombieManager;
    public Transform TurretGunTop;
    public Transform CarTransform;
    public ParticleSystem MuzzleFlash;
    public ScrapMetalManager ScrapMetalManager;
    public Camera MainCamera;
    public TextMeshProUGUI ScrapMetalForNextLevelText;
    public AudioSource ShootingSound;
    public AudioClip ShootingSoundClip;

    [Header("Settings")]
    public CurrentTurretLevel TurretLevel = CurrentTurretLevel.Normal;

    public float RotationSpeed = 180f;
    public float ShootingRange = 10f;
    public float AimTolerance = 2f;
    public float ShootingCooldown = 1f;
    public Vector3 AimOffset = new Vector3(0f, 1f, 0f);

    public CameraShake cameraShake;

    private Transform currentTarget;
    private Coroutine shakeCoroutine;
    private float nextShootTime = 0f;

    private void Start()
    {
        float Cost = ((int)TurretLevel + 1) * 100;

        ScrapMetalForNextLevelText.text = "Scrap metal for next level: " + Cost;
    }

    void Update()
    {
        MuzzleFlash.Stop();

        updateTurretStats();

        // Find a new target if we don't have one
        if (currentTarget == null)
        {
            FindClosestZombie();
        }

        if (currentTarget == null)
            return;

        float distance = Vector3.Distance(
            CarTransform.position,
            currentTarget.position
        );

        if (distance > ShootingRange)
        {
            currentTarget = null;
            return;
        }

        Vector3 direction =
            (currentTarget.position + AimOffset) - TurretGunTop.position;

        if (direction.sqrMagnitude < 0.001f)
            return;

        // Red X is forward
        Quaternion targetRotation =
            Quaternion.LookRotation(direction.normalized, Vector3.up)
            * Quaternion.Euler(0f, -90f, 0f);

        // Rotate towards target
        TurretGunTop.rotation = Quaternion.RotateTowards(
            TurretGunTop.rotation,
            targetRotation,
            RotationSpeed * Time.deltaTime
        );

        // Check if turret is aimed at zombie
        float angle = Quaternion.Angle(
            TurretGunTop.rotation,
            targetRotation
        );

        // Shoot when aimed and cooldown is finished
        if (angle <= AimTolerance && Time.time >= nextShootTime)
        {
            // Play Muzzle flash
            MuzzleFlash.Play();

            // Camera Shake
            cameraShake.ShakeCamera();

            // Play Shooting Sound
            ShootingSound.PlayOneShot(ShootingSoundClip);

            currentTarget.GetComponent<walkerAI>().Death(currentTarget);

            // Start shooting cooldown
            nextShootTime = Time.time + ShootingCooldown;
        }
    }

    void updateTurretStats()
    {
        switch (TurretLevel)
        {
            case CurrentTurretLevel.Normal:
                RotationSpeed = 180f;
                ShootingRange = 10f;
                AimTolerance = 2f;
                ShootingCooldown = 1f;
                break;
            case CurrentTurretLevel.Improved:
                RotationSpeed = 200f;
                ShootingRange = 12f;
                AimTolerance = 1.5f;
                ShootingCooldown = 0.5f;
                break;
            case CurrentTurretLevel.Reinforced:
                RotationSpeed = 250f;
                ShootingRange = 14f;
                AimTolerance = 1.2f;
                ShootingCooldown = 0.15f;
                break;
            case CurrentTurretLevel.Armored:
                RotationSpeed = 500f;
                ShootingRange = 16f;
                AimTolerance = 1f;
                ShootingCooldown = 0.05f;
                break;
            case CurrentTurretLevel.Military:
                RotationSpeed = 1000f;
                ShootingRange = 18f;
                AimTolerance = 0.8f;
                ShootingCooldown = 0.005f;
                break;
        }
    }

    void FindClosestZombie()
    {
        float closestDistance = Mathf.Infinity;

        foreach (var zombie in ZombieManager.Zombies)
        {
            if (zombie == null)
                continue;

            float distance = Vector3.Distance(
                CarTransform.position,
                zombie.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                currentTarget = zombie.transform;
            }
        }
    }

    public void UpgradeTurret()
    {
        if (TurretLevel < CurrentTurretLevel.Military)
        {
            int upgradeCost = ((int)TurretLevel + 1) * 100;

            if (ScrapMetalManager.ScrapMetalCount >= upgradeCost)
            {
                ScrapMetalManager.ScrapMetalCount -= upgradeCost;
                TurretLevel++;

                ScrapMetalForNextLevelText.text = "Scrap metal for next level: " + ((int)TurretLevel + 1) * 100;

                Debug.Log("Turret upgraded to: " + TurretLevel);
            }
            else
            {
                Debug.Log("Not enough scrap metal!");
            }
        }
        else
        {
            Debug.Log("Turret is already at maximum level.");
        }
    }

    public enum CurrentTurretLevel
    {
        Normal,
        Improved,
        Reinforced,
        Armored,
        Military
    }
}
