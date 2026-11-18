using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerJump3D : MonoBehaviour
{
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody rb;
    private bool isGrounded;
    private bool canJump = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        isGrounded = CheckGrounded();

        // Re-arm the jump only after leaving the ground and landing again
        if (!isGrounded)
        {
            canJump = false;
        }
        else if (rb.linearVelocity.y <= 0.01f)
        {
            canJump = true;
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded && canJump)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
            canJump = false;
        }
    }

    private bool CheckGrounded()
    {
        Collider[] hits = Physics.OverlapSphere(
            groundCheck.position, groundCheckRadius, groundLayer, QueryTriggerInteraction.Ignore);

        foreach (Collider hit in hits)
        {
            // Ignore the player's own colliders (including children)
            if (hit.transform == transform || hit.transform.IsChildOf(transform)) continue;
            return true;
        }
        return false;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}