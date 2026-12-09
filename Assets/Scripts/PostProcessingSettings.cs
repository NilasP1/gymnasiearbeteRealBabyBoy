using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PostProcessingSettings : MonoBehaviour
{
    [SerializeField] private GameSettings m_Settings;

    [SerializeField] private Volume globalVolume;

    private ColorAdjustments colorAdjustments;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        globalVolume.profile.TryGet(out colorAdjustments);

        colorAdjustments.postExposure.value = m_Settings.Brightness;
    }
}
