
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public Camera _Camera;
    public float CameraMoveDuration = 2f;

    public Transform _SettingsMenuTransform;

    [SerializeField] private UniversalRenderPipelineAsset _RenderPipelineAsset;
    [SerializeField] private GameSettings _GameSettings;
    [SerializeField] private AudioMixer audioMixer;

    private float SettingsMenuRenderScale = 0.3f;
    private float NormalRenderScale = 0.15f;

    public List<GameObject> _SettingCategoryPanels = new List<GameObject>();

    private Vector3 OriginalCameraPosition;
    private Quaternion OriginalCameraRotation;

    private Vector3 SettingsMenuPosition;
    private Quaternion SettingsMenuRotation;

    private Vector3 StartPosition;
    private Quaternion StartRotation;

    private Vector3 TargetPosition;
    private Quaternion TargetRotation;

    private float MoveTimer = 0f;
    private bool IsMoving = false;

    private void Start()
    {
        // Save original camera position and rotation
        OriginalCameraPosition = _Camera.transform.position;
        OriginalCameraRotation = _Camera.transform.rotation;

        // Save settings camera position and rotation
        SettingsMenuPosition = _SettingsMenuTransform.position;
        SettingsMenuRotation = _SettingsMenuTransform.rotation;

        QualitySettings.vSyncCount = _GameSettings.VSync ? 1 : 0;
    }

    private void Update()
    {
        if (IsMoving)
        {
            MoveTimer += Time.deltaTime;

            float t = Mathf.Clamp01(MoveTimer / CameraMoveDuration);

            // Move camera position
            _Camera.transform.position = Vector3.Lerp(
                StartPosition,
                TargetPosition,
                t
            );

            // Rotate camera
            _Camera.transform.rotation = Quaternion.Slerp(
                StartRotation,
                TargetRotation,
                t
            );

            // Stop when movement is finished
            if (t >= 1f)
            {
                IsMoving = false;
            }
        }
    }
    public void ChangeFullscreen(bool enabled)
    {
        Screen.fullScreen = enabled;

        Debug.Log("Fullscreen: " + Screen.fullScreen);
    }

    public void ChangeBrightness(float value)
    {
        _GameSettings.Brightness = value;
    }
    public void ChangeMasterVolume(float value)
    {
        float volume = Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f;

        audioMixer.SetFloat("MasterVolume", volume);

        Debug.Log($"Volume: " + volume);
    }

    public void ChangeFOV(float value)
    {
        _GameSettings.FOV = value;
    }

    public void ChangeVSync(bool enabled)
    {
        _GameSettings.VSync = enabled;
        QualitySettings.vSyncCount = enabled ? 1 : 0;

        Debug.Log("VSync: " + QualitySettings.vSyncCount);
    }

    private void MoveCamera(Vector3 position, Quaternion rotation)
    {
        StartPosition = _Camera.transform.position;
        StartRotation = _Camera.transform.rotation;

        TargetPosition = position;
        TargetRotation = rotation;

        MoveTimer = 0f;
        IsMoving = true;
    }

    public void StartGameButton()
    {
        SceneManager.LoadScene("MainScene");
    }

    public void OptionsButton()
    {
        MoveCamera(SettingsMenuPosition, SettingsMenuRotation);
        _RenderPipelineAsset.renderScale = SettingsMenuRenderScale;
    }

    public void BackButton()
    {
        MoveCamera(OriginalCameraPosition, OriginalCameraRotation);
        _RenderPipelineAsset.renderScale = NormalRenderScale;
    }

    public void QuitButton()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }

    public void SelectSettingCategory(GameObject obj)
    {
        foreach(GameObject m in _SettingCategoryPanels)
        {
            if (obj == m)
            {
                m.SetActive(true);
            }
            else
            {
                m.SetActive(false);
            }
        }
    }
}
