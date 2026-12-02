using UnityEngine;

// Moves an object up and down from where it starts in the scene.
// Put it on each cylinder and give each one different settings.
public class HazardUpDown : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float height = 3f;          // how far it travels (use a negative number to move DOWN from its start)
    [SerializeField] private float speed = 1f;           // higher = faster
    [SerializeField] private bool smooth = true;         // eases in and out instead of moving at a constant speed

    [Header("Timing")]
    [SerializeField] private float pauseAtStart = 0.5f;  // seconds it waits at its starting position
    [SerializeField] private float pauseAtEnd = 0.5f;    // seconds it waits at the far end (start + height)
    [SerializeField] private float startOffset = 0f;     // seconds; staggers cylinders so they aren't in sync

    private Vector3 startPosition;
    private Rigidbody rb;

    void Start()
    {
        startPosition = transform.position;

        // If there's a Rigidbody, make it kinematic so it moves on its own path
        // but still pushes the player properly.
        rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
        }
    }

    void Update()
    {
        if (rb == null)
            transform.position = GetPosition(Time.time);
    }

    void FixedUpdate()
    {
        if (rb != null)
            rb.MovePosition(GetPosition(Time.time));
    }

    private Vector3 GetPosition(float time)
    {
        float moveTime = 1f / Mathf.Max(speed, 0.01f);  // seconds for one trip
        float cycle = pauseAtStart + moveTime + pauseAtEnd + moveTime;
        float t = Mathf.Repeat(time + startOffset, cycle);

        float amount; // 0 = at start, 1 = at the far end

        if (t < pauseAtStart)
        {
            amount = 0f;                                   // waiting at start
        }
        else if (t < pauseAtStart + moveTime)
        {
            amount = (t - pauseAtStart) / moveTime;        // moving out
        }
        else if (t < pauseAtStart + moveTime + pauseAtEnd)
        {
            amount = 1f;                                   // waiting at far end
        }
        else
        {
            amount = 1f - (t - pauseAtStart - moveTime - pauseAtEnd) / moveTime; // coming back
        }

        if (smooth)
            amount = Mathf.SmoothStep(0f, 1f, amount);

        return startPosition + Vector3.up * (height * amount);
    }
}
