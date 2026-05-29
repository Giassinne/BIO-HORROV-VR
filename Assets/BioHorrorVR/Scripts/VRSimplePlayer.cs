using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

[RequireComponent(typeof(CharacterController))]
public class VRSimplePlayer : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float mouseSensitivity = 0.1f;
    public float gravity = -9.81f;
    
    public TextMeshProUGUI healthText;
    
    private float rotationX = 0f;
    private Camera cam;
    private bool isDead = false;
    private PlayerHealth playerHealth;
    private CharacterController controller;
    private Vector3 velocity;

    private InputAction moveAction;
    private InputAction lookAction;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        playerHealth = GetComponent<PlayerHealth>();
        if (playerHealth == null) playerHealth = gameObject.AddComponent<PlayerHealth>();
        
        cam = GetComponentInChildren<Camera>();
        UpdateUI();
        
        // Setup Actions
        moveAction = InputSystem.actions.FindAction("Player/Move");
        lookAction = InputSystem.actions.FindAction("Player/Look");

        if (moveAction != null) moveAction.Enable();
        if (lookAction != null) lookAction.Enable();

        if (UnityEngine.XR.XRSettings.enabled)
        {
            // VR specific setup if needed
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        playerHealth.OnDeath.AddListener(OnPlayerDeath);
        playerHealth.OnHealthChanged.AddListener((val) => UpdateUI());
    }

    void Update()
    {
        if (isDead) return;
        if (VRSimpleGameManager.Instance != null && !VRSimpleGameManager.Instance.IsGameStarted) return;

        HandleMovement();
        HandleLook();
    }

    void HandleMovement()
    {
        // Grounded check for gravity
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        Vector2 input = Vector2.zero;
        if (moveAction != null)
        {
            input = moveAction.ReadValue<Vector2>();
        }

        // Calculate move direction relative to camera orientation
        Vector3 forward = cam != null ? cam.transform.forward : transform.forward;
        Vector3 right = cam != null ? cam.transform.right : transform.right;

        forward.y = 0;
        right.y = 0;
        forward.Normalize();
        right.Normalize();

        Vector3 move = (right * input.x + forward * input.y);
        controller.Move(move * moveSpeed * Time.deltaTime);

        // Apply gravity
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void HandleLook()
    {
        if (lookAction == null) return;

        Vector2 lookDelta = lookAction.ReadValue<Vector2>();

        // Better VR detection: check if there's an active HMD
        bool isVR = false;
        var hmd = InputSystem.GetDevice<UnityEngine.InputSystem.XR.XRHMD>();
        if (hmd != null && hmd.added) isVR = true;

        if (isVR)
        {
            // In VR, the HMD handles head rotation via TrackedPoseDriver on the camera.
            // We only rotate the root transform (for smooth turning) using the joystick.
            float turn = lookDelta.x * moveSpeed * 20f * Time.deltaTime;
            transform.Rotate(Vector3.up * turn);
        }
        else
        {
            // Keyboard/Mouse look
            float mouseX = lookDelta.x * mouseSensitivity;
            float mouseY = lookDelta.y * mouseSensitivity;

            rotationX -= mouseY;
            rotationX = Mathf.Clamp(rotationX, -90f, 90f);

            if (cam != null)
            {
                cam.transform.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
            }
            transform.Rotate(Vector3.up * mouseX);
        }
    }

    public void TakeDamage(float amount)
    {
        if (playerHealth != null) playerHealth.TakeDamage(amount);
    }

    void OnPlayerDeath()
    {
        isDead = true;
        if (VRSimpleGameManager.Instance != null)
            VRSimpleGameManager.Instance.EndGame(false);
    }

    void UpdateUI()
    {
        if (healthText != null && playerHealth != null) 
            healthText.text = "HEALTH: " + Mathf.CeilToInt(playerHealth.currentHealth);
    }
}

