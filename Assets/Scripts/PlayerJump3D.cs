using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerJump3D : MonoBehaviour
{
    [Header("Jumping")]
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private float doubleJumpForce = 7f;     // force of the mid-air jump
    [SerializeField] private int maxJumps = 2;               // 1 = single jump, 2 = double jump

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;          // empty object at the player's feet
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer = ~0;      // ~0 = Everything (the player itself is ignored in code)

    private Rigidbody rb;
    private bool isGrounded;
    private int jumpsUsed;
    private readonly Collider[] hits = new Collider[8];

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        isGrounded = CheckGrounded();

        // Refill jumps when standing on something. The velocity check stops the
        // refill from happening in the first frame after a jump, while the feet
        // are still touching the ground.
        if (isGrounded && rb.linearVelocity.y <= 0.01f)
            jumpsUsed = 0;

        // Walked off an edge without jumping: that uses up the ground jump,
        // so the player still gets their mid-air jump.
        if (!isGrounded && jumpsUsed == 0)
            jumpsUsed = 1;

        if (Keyboard.current.spaceKey.wasPressedThisFrame && jumpsUsed < maxJumps)
        {
            float force = jumpsUsed == 0 ? jumpForce : doubleJumpForce;
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, force, rb.linearVelocity.z);
            jumpsUsed++;
        }
    }

    private bool CheckGrounded()
    {
        if (groundCheck == null)
        {
            Debug.LogWarning("PlayerJump3D: Ground Check is not assigned on " + name, this);
            return false;
        }

        int count = Physics.OverlapSphereNonAlloc(
            groundCheck.position, groundCheckRadius, hits, groundLayer, QueryTriggerInteraction.Ignore);

        for (int i = 0; i < count; i++)
        {
            // Skip the player's own colliders so the check can't count the
            // player's body as ground (that's what caused the endless jumping).
            if (hits[i].attachedRigidbody == rb) continue;
            if (hits[i].transform.IsChildOf(transform)) continue;

            return true;
        }

        return false;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
