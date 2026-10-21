using UnityEngine;

public class Hazard : MonoBehaviour
{
    [SerializeField] private Transform respawnPoint;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Respawn(collision.gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Respawn(other.gameObject);
        }
    }

    public void Respawn(GameObject player)
    {
        if (!GameManager.Instance.isPlaying) return;

        GameManager.Instance.LoseLife();

        Rigidbody rb = player.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.position = respawnPoint.position;
        }
        else
        {
            player.transform.position = respawnPoint.position;
        }
    }
}
