using UnityEngine;

// First-person controller.
//   Body (this object)  -> rotates LEFT/RIGHT (yaw)  around the world Y axis.
//   Camera (child)      -> rotates UP/DOWN (pitch) around its own local X axis.
// Splitting the two rotations is what stops the view from rolling/tilting sideways.
// Pausing (timeScale 0) and the pause/cursor logic live in PauseMenuController / GameManager.
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public Transform cameraTransform;
    public float moveSpeed = 6f;
    public float mouseSensitivityScale = 1f;   // multiplied by the Options slider value
    public float gravity = -20f;
    public float jumpHeight = 1.2f;

    CharacterController controller;
    Vector3 velocity;                          // only the Y part is used (gravity / jump)
    float pitch;                               // accumulated up/down angle in degrees

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;                                            // paused
        if (GameManager.Instance != null && GameManager.Instance.IsEnded) return;    // game over

        Look();
        Move();
    }

    void Look()
    {
        // Ignore the mouse while the cursor is free (menus open).
        if (Cursor.lockState != CursorLockMode.Locked || cameraTransform == null) return;

        float sens = GameSettings.MouseSensitivity * mouseSensitivityScale;

        // GetAxis("Mouse X/Y") already returns "how far the mouse moved this frame".
        // That is why we do NOT multiply by Time.deltaTime here (it would make the camera
        // feel slower at high FPS and faster at low FPS).
        float yaw = Input.GetAxis("Mouse X") * sens;
        float pitchDelta = Input.GetAxis("Mouse Y") * sens;

        // Mouse up = positive Y, but looking UP means rotating by a NEGATIVE X angle in Unity,
        // so we SUBTRACT. Clamp stops the player from flipping over (can't look past straight up/down).
        pitch = Mathf.Clamp(pitch - pitchDelta, -80f, 80f);

        // Absolute pitch each frame (not "+=") => no drift; yaw & roll are 0 on the camera.
        cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        // Turn the whole body left/right; the camera is a child, so it turns with it.
        transform.Rotate(0f, yaw, 0f);
    }

    void Move()
    {
        // transform.right / forward are the body's directions in WORLD space, so
        // "forward" always means "where the player is facing", not world +Z.
        Vector3 input = transform.right * Input.GetAxis("Horizontal")
                      + transform.forward * Input.GetAxis("Vertical");

        // Holding W+D gives length ~1.41; normalising prevents faster diagonal movement.
        if (input.sqrMagnitude > 1f) input.Normalize();

        // A small downward push while grounded keeps isGrounded reliably true on the floor.
        if (controller.isGrounded && velocity.y < 0f) velocity.y = -2f;

        // Jump speed from physics: v = sqrt(h * -2 * g)  (gravity is negative, so -2g is positive).
        if (controller.isGrounded && Input.GetButtonDown("Jump"))
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        velocity.y += gravity * Time.deltaTime;            // gravity is acceleration -> add over time

        // Move() wants a displacement for THIS frame, so speed (units/sec) * deltaTime.
        controller.Move((input * moveSpeed + Vector3.up * velocity.y) * Time.deltaTime);
    }
}
