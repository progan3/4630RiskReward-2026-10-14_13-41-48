using UnityEngine;

public class Collectible : MonoBehaviour
{
    [Range(1, 4)]
    [SerializeField] private int points = 1;

    [Header("Sound")]
    [SerializeField] private AudioClip collectSound;
    [SerializeField, Range(0f, 1f)] private float collectVolume = 1f;

    private bool collected = false;

    void OnTriggerEnter(Collider other)
    {
        if (collected) return;
        if (!other.CompareTag("Player")) return;

        collected = true;
        PlayCollectSound();
        GameManager.Instance.AddScore(points);
        Destroy(gameObject);
    }

    private void PlayCollectSound()
    {
        if (collectSound == null)
        {
            Debug.LogWarning("Collectible: no Collect Sound assigned on " + name, this);
            return;
        }

        // PlayClipAtPoint makes its own temporary object, so the sound keeps
        // playing after this collectible is destroyed. Playing it at the camera
        // keeps it at full volume.
        Vector3 pos = Camera.main != null ? Camera.main.transform.position : transform.position;
        AudioSource.PlayClipAtPoint(collectSound, pos, collectVolume);
    }
}
