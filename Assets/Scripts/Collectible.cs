using UnityEngine;

public class Collectible : MonoBehaviour
{
    [Range(1, 3)]
    [SerializeField] private int points = 1;

    private bool collected = false;

    void OnTriggerEnter(Collider other)
    {
        if (collected) return;
        if (!other.CompareTag("Player")) return;

        collected = true;
        GameManager.Instance.AddScore(points);
        Destroy(gameObject);
    }
}