using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float turnSpeed = 12f;

    private Rigidbody rb;
    private Transform cam;
    private Vector2 moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        cam = Camera.main.transform;
    }

    void Update()
    {
        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current.aKey.isPressed)
            horizontal = -1f;

        if (Keyboard.current.dKey.isPressed)
            horizontal = 1f;

        if (Keyboard.current.sKey.isPressed)
            vertical = -1f;

        if (Keyboard.current.wKey.isPressed)
            vertical = 1f;

        moveInput = new Vector2(horizontal, vertical);
    }

    void FixedUpdate()
    {
        // Camera's forward/right flattened onto the ground plane
        Vector3 fwd = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;

        Vector3 movement = (fwd * moveInput.y + right * moveInput.x).normalized;

        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);

        // Face the direction of travel
        if (movement.sqrMagnitude > 0.001f)
        {
            Quaternion target = Quaternion.LookRotation(movement);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, target, turnSpeed * Time.fixedDeltaTime));
        }
    }
}