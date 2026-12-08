
using UnityEngine;

public class PoliceCarLight : MonoBehaviour
{
    public Light Light;
    public float FlashSpeed = 40f;
    public float MaxIntensity = 40f;
    public float MinIntensity = 0f;

    private bool IsFading = false;

    void Start()
    {
        Light = GetComponent<Light>();
    }

    void Update()
    {
        if (Light == null) return;

        if (IsFading)
        {
            Light.intensity -= FlashSpeed * Time.deltaTime;

            if (Light.intensity <= MinIntensity)
            {
                Light.intensity = MinIntensity;
                IsFading = false;
            }
        }
        else
        {
            Light.intensity += FlashSpeed * Time.deltaTime;

            if (Light.intensity >= MaxIntensity)
            {
                Light.intensity = MaxIntensity;
                IsFading = true;
            }
        }
    }
}
