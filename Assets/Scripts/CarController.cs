using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using TMPro;

[RequireComponent(typeof(PlayerInput), typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    public bool IsInCar => _isInCar;
    public bool IsInTransition => _isInTransition;
    public float CurrentMotorTorque => _currentMotorTorque;
    public float CurrentSpeed => _currentForwardSpeed;
    public float CurrentSteerRange => _currentSteerRange;

    public UnityEvent OnEnterCar => _onEnterCar;
    public UnityEvent OnExitCar => _onExitCar;

    [Header("References")]
    [SerializeField] List<WheelData> _wheels;
    [SerializeField] private Camera _mainCamera;
    [SerializeField] private CameraShake _shake;

    [SerializeField] private Transform _exitPoint;
    [SerializeField] private Transform _orbitPoint;
    [SerializeField] private Transform _orbitPivot;
    [SerializeField] private GameObject _PlayerFlashlight;
    [SerializeField] private AudioSource _engineSound;
    [SerializeField] private AudioClip _engineSoundClip;

    [Header("Camera Settings")]
    [SerializeField] private float _cameraTransitionSpeed = 5f;
    [SerializeField] private float _cameraTurnSensitivity = 5f;
    [SerializeField] private float _minCameraPitch = -25f;
    [SerializeField] private float _maxCameraPitch = 25f;
    [SerializeField] private float _fovChangeIntensity = 1.5f;
    [SerializeField] private float _fovChangeSpeed = 5f;

    [Header("Sound Settings")]
    [SerializeField] private Vector2 _enginePitchRange = new Vector2(0.5f, 2f);
    [SerializeField] private float _enginePitchLerpSpeed = 5f;

    [Header("Car Settings")]
    [SerializeField] private float _motorTorque = 2000f;
    [SerializeField] private float _brakeTorque = 2000f;
    [SerializeField] private float _maxSpeed = 20f;
    [SerializeField] private float _steerRange = 30f;
    [SerializeField] private float _steerRangeAtMaxSpeed = 10f;
    [SerializeField] private float _wheelModelLerpSpeed = 5f;
    [SerializeField] private float _LightIntensity = 1f;
    [SerializeField] private Vector3 _lastCameraParentOffset = new Vector3(0, 0, 0);
    [SerializeField] private GameObject _LightObject1;
    [SerializeField] private GameObject _LightObject2;
    [SerializeField] private List<TextMeshProUGUI> _TextsForShowingStats = new List<TextMeshProUGUI>();

    [Header("Suspension Settings")]
    [SerializeField] private WheelCollider _RightFrontSuspension;
    [SerializeField] private WheelCollider _LeftFrontSuspension;
    [SerializeField] private WheelCollider _RightRearSuspension;
    [SerializeField] private WheelCollider _LeftRearSuspension;

    [Header("Events")]
    [SerializeField] private UnityEvent _onEnterCar;
    [SerializeField] private UnityEvent _onExitCar;

    private PlayerInput _input;
    private Rigidbody _rb;

    private Vector2 _moveInput = Vector2.zero;
    private Vector2 _lookInput = Vector2.zero;

    private float _currentMotorTorque = 0f;
    private float _currentSteerRange = 0f;
    public float _currentForwardSpeed = 0f;
    private float _currentSpeedFactor = 0f;
    private Transform _lastCameraParent = null;
    private Vector3 _lastCameraLocalPos;

    private float _yaw = 0f;
    private float _pitch = 0f;
    private float _defaultFov = 0f;

    private bool _isInCar = false;
    private bool _isInTransition = false;

    private void Start()
    {
        _input = GetComponent<PlayerInput>();
        _rb = GetComponent<Rigidbody>();

        _rb.constraints = RigidbodyConstraints.FreezeAll;

        // Smooth visual movement between physics updates
        _rb.interpolation = RigidbodyInterpolation.Interpolate;

        _input.enabled = false;
    }

    private void FixedUpdate()
    {
        if (!_isInCar || _isInTransition) return;
        UpdateSpeed();
        HandleDriving();
        HandleSteering();
        HandleEngineSound();
    }

    private void Update()
    {
        if (!_isInCar || _isInTransition) return;
        SyncWheelModels();
    }

    private void LateUpdate()
    {
        if (!_isInCar || _isInTransition) return;
        HandleCamera();
    }

    private void SyncWheelModels()
    {
        foreach (var wheel in _wheels)
        {
            if (wheel.Model == null) continue;

            wheel.Collider.GetWorldPose(out Vector3 pos, out Quaternion rot);

            Vector3 targetPos = pos + wheel.PositionOffset;
            Quaternion targetRot = Quaternion.Euler(rot.eulerAngles + wheel.RotationOffset);

            wheel.Model.position = Vector3.Lerp(wheel.Model.position, targetPos, _wheelModelLerpSpeed * Time.deltaTime);
            wheel.Model.rotation = Quaternion.Slerp(wheel.Model.rotation, targetRot, _wheelModelLerpSpeed * Time.deltaTime);
            wheel.Model.localScale += wheel.ScaleOffset;
        }
    }

    private void HandleCamera()
    {
        float mouseX = _lookInput.x * Time.deltaTime * _cameraTurnSensitivity;
        float mouseY = _lookInput.y * Time.deltaTime * _cameraTurnSensitivity;

        _yaw += mouseX;
        _pitch -= mouseY;
        _pitch = Mathf.Clamp(_pitch, _minCameraPitch, _maxCameraPitch);

        // Increase fov the faster you drive forwards
        _mainCamera.fieldOfView = Mathf.Lerp(_mainCamera.fieldOfView, _defaultFov + _fovChangeIntensity * Mathf.Max(0, _currentForwardSpeed), _fovChangeSpeed * Time.deltaTime);

        // Orbit point is child of orbit pivot, so rotate pivot and point will rotate as well
        _orbitPivot.localRotation = Quaternion.Euler(_pitch, _yaw, 0f);

        // Set camera position to orbit point and rotate facing pivot
        _mainCamera.transform.position = _orbitPoint.position + _shake.ShakeOffset; 
        _mainCamera.transform.LookAt(_orbitPivot);
    }

    private void UpdateSpeed()
    {
        // Calculate current speed along the car's forward axis
        _currentForwardSpeed = Vector3.Dot(transform.forward, _rb.linearVelocity);
        _currentSpeedFactor = Mathf.InverseLerp(0, _maxSpeed, Mathf.Abs(_currentForwardSpeed)); // Normalized speed factor
    }

    private void HandleDriving()
    {
        // Reduce motor torque at high speeds
        _currentMotorTorque = Mathf.Lerp(_motorTorque, 0, _currentSpeedFactor);

        bool changingDirection =
            Mathf.Abs(_currentForwardSpeed) > 0.1f &&
            Mathf.Sign(_moveInput.y) != Mathf.Sign(_currentForwardSpeed);

        foreach (var wheel in _wheels.Where(x => x.Motorized))
        {
            if (changingDirection)
            {
                wheel.Collider.motorTorque = 0f;
                wheel.Collider.brakeTorque = Mathf.Abs(_moveInput.y) * _brakeTorque;
            }
            else
            {
                wheel.Collider.motorTorque = _moveInput.y * _currentMotorTorque;
                wheel.Collider.brakeTorque = 0f;
            }
        }
    }

    private void HandleSteering()
    {
        // Reduce steering at high speeds
        _currentSteerRange = Mathf.Lerp(_steerRange, _steerRangeAtMaxSpeed, _currentSpeedFactor);

        foreach (var wheel in _wheels.Where(x => x.Steerable))
        {
            wheel.Collider.steerAngle = _moveInput.x * _currentSteerRange;
        }
    }

    public void OnLook(InputValue value) => _lookInput = value.Get<Vector2>();

    public void OnMove(InputValue value) => _moveInput = value.Get<Vector2>();

    public void EnterCar() => StartCoroutine(EnterCarRoutine());
    private IEnumerator EnterCarRoutine()
    {
        if (IsInCar) yield break;

        _PlayerFlashlight.SetActive(false);
        _isInTransition = true;
        _isInCar = true;
        _onEnterCar?.Invoke();

        _lastCameraParent = _mainCamera.transform.parent;
        _lastCameraLocalPos = _mainCamera.transform.localPosition;

        _mainCamera.transform.SetParent(transform);
        _lastCameraParent.transform.SetParent(transform);
        _lastCameraParent.transform.localPosition = _lastCameraParentOffset;
        _defaultFov = _mainCamera.fieldOfView;

        Cursor.lockState = CursorLockMode.Locked;

        while (Vector3.Distance(_mainCamera.transform.position, _orbitPoint.position) > 0.01f)
        {
            _mainCamera.transform.LookAt(_orbitPivot);
            _mainCamera.transform.position = Vector3.Lerp(_mainCamera.transform.position, _orbitPoint.position, Time.deltaTime * _cameraTransitionSpeed);
            yield return null;
        }

        _rb.constraints = RigidbodyConstraints.None;
        _isInTransition = false;
        _input.enabled = true;

        _engineSound.clip = _engineSoundClip;
        _engineSound.loop = true;
        _engineSound.Play();
    }

    public void ExitCar() => StartCoroutine(ExitCarRoutine());
    private IEnumerator ExitCarRoutine()
    {
        if (!IsInCar) yield break;

        _input.enabled = false;
        _isInCar = false;
        _onExitCar?.Invoke();

        _rb.constraints = RigidbodyConstraints.FreezeAll;
        Cursor.lockState = CursorLockMode.None;

        _mainCamera.transform.position = _exitPoint.TransformPoint(_lastCameraLocalPos);
        _mainCamera.transform.rotation = _exitPoint.rotation;
        _mainCamera.fieldOfView = _defaultFov;

        _lastCameraParent.transform.SetParent(null);
        ResetCameraParent();

        _orbitPivot.localRotation = Quaternion.identity;
        _yaw = 0;
        _pitch = 0;
        _PlayerFlashlight.SetActive(true);

        _engineSound.Stop();
    }

    private void ResetCameraParent()
    {
        _lastCameraParent.SetPositionAndRotation(_exitPoint.position, _exitPoint.rotation);

        _mainCamera.transform.SetParent(_lastCameraParent);
        _mainCamera.transform.SetLocalPositionAndRotation(_lastCameraLocalPos, Quaternion.identity);
    }

    public void ChangeCarStats(float motorTorque, float brakeTorque, float maxSpeed, float lightintensity, float suspension, float tiregrip)
    {
        _motorTorque = motorTorque;
        _brakeTorque = brakeTorque;
        _maxSpeed = maxSpeed;
        _LightIntensity = lightintensity;

        _RightFrontSuspension.suspensionDistance = suspension;
        _LeftFrontSuspension.suspensionDistance = suspension;
        _RightRearSuspension.suspensionDistance = suspension;
        _LeftRearSuspension.suspensionDistance = suspension;

        foreach (var wheel in _wheels)
        {
            wheel.Collider.forwardFriction = SetTireGrip(wheel.Collider.forwardFriction, tiregrip);
            wheel.Collider.sidewaysFriction = SetTireGrip(wheel.Collider.sidewaysFriction, tiregrip);
        }

        if (_TextsForShowingStats.Count >= 6)
        {
            _TextsForShowingStats[0].text = "Motor Torque: " + motorTorque.ToString("F0");
            _TextsForShowingStats[1].text = "Brake Torque: " + brakeTorque.ToString("F0");
            _TextsForShowingStats[2].text = "Max Speed: " + maxSpeed.ToString("F1");
            _TextsForShowingStats[3].text = "Light Intensity: " + lightintensity.ToString("F1");
            _TextsForShowingStats[4].text = "Suspension: " + suspension.ToString("F2");
            _TextsForShowingStats[5].text = "Tire Grip: " + tiregrip.ToString("F2");
        }
    }

    private void HandleEngineSound()
    {
        float targetPitch = Mathf.Lerp(
            _enginePitchRange.x,
            _enginePitchRange.y,
            _currentSpeedFactor
        );

        _engineSound.pitch = Mathf.Lerp(
            _engineSound.pitch,
            targetPitch,
            _enginePitchLerpSpeed * Time.fixedDeltaTime
        );
    }

    private WheelFrictionCurve SetTireGrip(WheelFrictionCurve frictionCurve, float tireGrip)
    {
        frictionCurve.stiffness = tireGrip;
        return frictionCurve;
    }
}