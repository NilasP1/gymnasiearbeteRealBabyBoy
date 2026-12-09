using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Vector2 movementInput;
    private Vector2 lookInput;
    public Rigidbody rb;
    public float speed = 5f;
    public Light playerFlashlight;

    [SerializeField] private Transform cameraTransform;
    [SerializeField] private CameraShake cameraShake;
    [SerializeField] private GameSettings gameSettings;

    public float mouseSensitivity = 100f;

    private Vector3 initialCameraPosition;
    private float xRotation = 0f;

    public void OnMove(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Debug.Log("Jump");
        }
    }

    private void Start()
    {
        cameraTransform.gameObject.GetComponent<Camera>().fieldOfView = gameSettings.FOV;

        initialCameraPosition = cameraTransform.localPosition;
        // Lock the cursor and make it invisible
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void FixedUpdate()
    {
        Vector3 movement =
            transform.forward * movementInput.y +
            transform.right * movementInput.x;

        rb.MovePosition(
            rb.position + movement * speed * Time.fixedDeltaTime
        );
    }

    private void Update()
    { 
        float mouseX = lookInput.x * mouseSensitivity * Time.deltaTime;
        float mouseY = lookInput.y * mouseSensitivity * Time.deltaTime;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        cameraTransform.localPosition = initialCameraPosition + cameraShake.ShakeOffset;
        transform.Rotate(Vector3.up * mouseX);
    } 

    public void ResetCamera()
    {        
        xRotation = 0f;
    }

    public void ToggleFlashlight(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            playerFlashlight.enabled = !playerFlashlight.enabled;
        }
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        lookInput = context.ReadValue<Vector2>();
    }
}
