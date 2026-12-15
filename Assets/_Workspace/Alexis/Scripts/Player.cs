using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(CharacterController))]
public class Player : MonoBehaviour
{
    [Header("Gravity")]
    public float gravity = -20f;
    private float verticalVelocity = 0f;
    
    [Header("Mouse Smoothing")]
    [Range(1f, 30f)]
    public float mouseSmoothness = 15f;
    
    [Header("Head Bob")]
    public float bobFrequency = 8f;
    public float bobVerticalAmount = 0.035f;
    public float bobHorizontalAmount = 0.02f;
    public float bobSmoothness = 8f;

    private Vector3 cameraInitialPosition;
    private float bobTimer;

    private Vector2 smoothedMouseDelta;
    [Header("Movement")]
    public float moveSpeed = 5f;

    [Header("Camera")]
    public Transform playerCamera;
    public float mouseSensitivity = 0.1f;
    public float maxLookAngle = 85f;

    private float rotationX = 0f;
    private CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        cameraInitialPosition = playerCamera.localPosition;

        // Empêche le joueur de basculer ou de tourner physiquement.
        transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Cursor.lockState != CursorLockMode.Locked)
            return;
        RotateCamera();
        MovePlayer();
        HeadBob();
    }

    void MovePlayer()
    {
        if (Keyboard.current == null) return;

        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current.aKey.isPressed) horizontal -= 1f;
        if (Keyboard.current.dKey.isPressed) horizontal += 1f;
        if (Keyboard.current.wKey.isPressed) vertical += 1f;
        if (Keyboard.current.sKey.isPressed) vertical -= 1f;

        Vector3 move = transform.right * horizontal
                     + transform.forward * vertical;

        move = Vector3.ClampMagnitude(move, 1f);
        // Gravité
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;

        // Combine déplacement horizontal et vertical
        Vector3 velocity = move * moveSpeed;
        velocity.y = verticalVelocity;

        // Déplacement avec gestion des collisions.
        controller.Move(velocity * Time.deltaTime);
    }

    void RotateCamera()
    {
        if (Mouse.current == null || playerCamera == null) return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        
        smoothedMouseDelta = Vector2.Lerp(
            smoothedMouseDelta,
            mouseDelta,
            1f - Mathf.Exp(-mouseSmoothness * Time.deltaTime)
        );

        float mouseX = smoothedMouseDelta.x * mouseSensitivity;
        float mouseY = smoothedMouseDelta.y * mouseSensitivity;

        // Seule la rotation horizontale du joueur est modifiée.
        transform.Rotate(0f, mouseX, 0f);

        rotationX -= mouseY;
        rotationX = Mathf.Clamp(
            rotationX,
            -maxLookAngle,
            maxLookAngle
        );

        // La caméra ne tourne que verticalement sur son axe local.
        playerCamera.localRotation =
            Quaternion.Euler(rotationX, 0f, 0f);
    }
    
    void HeadBob()
    {
        if (playerCamera == null || controller == null)
            return;

        // On vérifie que le joueur se déplace réellement au sol.
        Vector3 horizontalVelocity = controller.velocity;
        horizontalVelocity.y = 0f;

        bool isWalking =
            controller.isGrounded &&
            horizontalVelocity.magnitude > 0.1f;

        Vector3 targetPosition = cameraInitialPosition;

        if (isWalking)
        {
            bobTimer += Time.deltaTime * bobFrequency;

            targetPosition.y +=
                Mathf.Sin(bobTimer * 2f) * bobVerticalAmount;

            targetPosition.x +=
                Mathf.Cos(bobTimer) * bobHorizontalAmount;
        }
        else
        {
            bobTimer = 0f;
        }

        playerCamera.localPosition = Vector3.Lerp(
            playerCamera.localPosition,
            targetPosition,
            1f - Mathf.Exp(-bobSmoothness * Time.deltaTime)
        );
    }
}


