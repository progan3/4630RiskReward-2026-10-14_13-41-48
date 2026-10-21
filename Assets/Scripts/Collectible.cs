using UnityEngine;

public class Collectible : MonoBehaviour
{
    [Range(1, 3)]
    [SerializeField] private int points = 1;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        GameManager.Instance.AddScore(points);
        Destroy(gameObject);
    }
}