using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    [SerializeField] private float shakeAmount = 0.15f;
    [SerializeField] private float shakeDuration = 0.12f;

    public Vector3 ShakeOffset { get; private set; }

    private Coroutine shakeCoroutine;

    public void ShakeCamera()
    {
        if (shakeCoroutine != null)
            StopCoroutine(shakeCoroutine);

        shakeCoroutine = StartCoroutine(Shake());
    }

    private IEnumerator Shake()
    {
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            ShakeOffset = Random.insideUnitSphere * shakeAmount;

            elapsed += Time.deltaTime;
            yield return null;
        }

        ShakeOffset = Vector3.zero;
        shakeCoroutine = null;
    }
}
