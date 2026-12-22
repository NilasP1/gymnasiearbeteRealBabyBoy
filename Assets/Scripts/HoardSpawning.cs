
using UnityEngine;
using TMPro;
using System.Collections;

public class HoardSpawning : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DifficultyControler difficultyControler;
    [SerializeField] private ZombieManager zombieManager;

    [Header("Hoard Settings")]
    [SerializeField] private int hoardZombieCount;
    [SerializeField] private float zombieAmountMultiplier = 1.5f;

    [Header("Random Hoard Settings")]
    [SerializeField] private bool randomHoardEnabled = true;
    [SerializeField] private float minTimeBetweenHoards = 120f;
    [SerializeField] private float maxTimeBetweenHoards = 300f;
    [SerializeField] private float hoardDuration = 60f;

    [Header("Announcement Settings")]
    [SerializeField] private TextMeshProUGUI hoardAnnouncement;
    [SerializeField] private float fadeDuration = 1.5f;
    [SerializeField] private float announcementDuration = 5f;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip hoardSound;

    private Coroutine hoardCoroutine;
    private Coroutine announcementCoroutine;
    private int originalZombieCount;

    private void Start()
    {
        if (hoardAnnouncement != null)
        {
            hoardAnnouncement.alpha = 0f;
        }

        if (randomHoardEnabled)
        {
            hoardCoroutine = StartCoroutine(RandomHoardRoutine());
        }
    }

    private IEnumerator RandomHoardRoutine()
    {
        while (true)
        {
            float waitTime = Random.Range(
                minTimeBetweenHoards,
                maxTimeBetweenHoards
            );

            yield return new WaitForSeconds(waitTime);

            if (!difficultyControler.CurrentlyHoardEventActive)
            {
                StartHoardEvent();

                yield return new WaitForSeconds(hoardDuration);

                EndHoardEvent();
            }
        }
    }

    public void StartHoardEvent()
    {
        if (difficultyControler.CurrentlyHoardEventActive)
            return;

        difficultyControler.CurrentlyHoardEventActive = true;

        // Store the original zombie limit
        originalZombieCount = zombieManager.MaxZombieCount;

        // Increase zombie limit
        hoardZombieCount = Mathf.RoundToInt(
            originalZombieCount * zombieAmountMultiplier
        );

        zombieManager.MaxZombieCount = hoardZombieCount;

        // Show announcement
        if (announcementCoroutine != null)
        {
            StopCoroutine(announcementCoroutine);
        }

        announcementCoroutine = StartCoroutine(ShowHoardAnnouncement());
    }

    public void EndHoardEvent()
    {
        if (!difficultyControler.CurrentlyHoardEventActive)
            return;

        difficultyControler.CurrentlyHoardEventActive = false;

        // Restore the original zombie limit
        zombieManager.MaxZombieCount = originalZombieCount;
    }

    private IEnumerator ShowHoardAnnouncement()
    {
        if (hoardAnnouncement == null)
            yield break;

        hoardAnnouncement.text =
            "A HORDE IS UPON US!\n" +
            "Zombie Spawn Multiplier: x" +
            zombieAmountMultiplier.ToString("0.0");

        // Play sound effect
        if (audioSource != null && hoardSound != null)
        {
            audioSource.PlayOneShot(hoardSound);
        }

        // Fade in
        yield return StartCoroutine(FadeText(0f, 1f));

        // Keep text visible
        yield return new WaitForSeconds(announcementDuration);

        // Fade out
        yield return StartCoroutine(FadeText(1f, 0f));
    }

    private IEnumerator FadeText(float startAlpha, float endAlpha)
    {
        float elapsed = 0f;

        hoardAnnouncement.alpha = startAlpha;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            hoardAnnouncement.alpha = Mathf.Lerp(
                startAlpha,
                endAlpha,
                elapsed / fadeDuration
            );

            yield return null;
        }

        hoardAnnouncement.alpha = endAlpha;
    }

    private void OnDestroy()
    {
        if (hoardCoroutine != null)
            StopCoroutine(hoardCoroutine);

        if (announcementCoroutine != null)
            StopCoroutine(announcementCoroutine);
    }
}
