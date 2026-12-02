using UnityEngine;

public class Hazard : MonoBehaviour
{
    [SerializeField] private Transform respawnPoint;
    [SerializeField] private float hitCooldown = 0.5f;

    [Header("Sound")]
    [SerializeField] private AudioClip hitSound;
    [SerializeField, Range(0f, 1f)] private float hitVolume = 1f;

    private static float lastHitTime = -999f;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            Respawn(collision.gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            Respawn(other.gameObject);
    }

    public void Respawn(GameObject player)
    {
        if (Time.time - lastHitTime < hitCooldown) return;
        if (GameManager.Instance != null && !GameManager.Instance.isPlaying) return;

        if (respawnPoint == null)
        {
            Debug.LogError("Hazard: respawnPoint is not assigned on " + name);
            return;
        }

        lastHitTime = Time.time;

        PlayHitSound();

        Rigidbody rb = player.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.position = respawnPoint.position;
        }
        player.transform.position = respawnPoint.position;

        if (GameManager.Instance != null)
            GameManager.Instance.LoseLife();
    }

    private void PlayHitSound()
    {
        Debug.Log("Hit sound: " + (hitSound != null ? hitSound.name : "NONE"));
        if (hitSound == null) return;

        // Play at the camera so it's full volume no matter where the hazard is.
        Vector3 pos = Camera.main != null ? Camera.main.transform.position : transform.position;
        AudioSource.PlayClipAtPoint(hitSound, pos, hitVolume);
    }
}
