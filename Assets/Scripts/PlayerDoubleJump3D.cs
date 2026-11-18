using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerDoubleJump3D : MonoBehaviour
{
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private float airJumpForce = 7f;   // force for the second jump
    [SerializeField] private int maxJumps = 2;          // 2 = double jump, 3 = triple jump, etc.
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody rb;
    private bool isGrounded;
    private int jumpsRemaining;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        jumpsRemaining = maxJumps;
    }

    void Update()
    {
        isGrounded = CheckGrounded();

        if (isGrounded && rb.linearVelocity.y <= 0.01f)
        {
            // Landed: restore all jumps
            jumpsRemaining = maxJumps;
        }
        else if (!isGrounded && jumpsRemaining == maxJumps)
        {
            // Walked off a ledge without jumping: the "ground jump" is used up
            jumpsRemaining = maxJumps - 1;
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame && jumpsRemaining > 0)
        {
            // First jump uses jumpForce, any jump in mid-air uses airJumpForce
            float force = isGrounded ? jumpForce : airJumpForce;
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, force, rb.linearVelocity.z);
            jumpsRemaining--;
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