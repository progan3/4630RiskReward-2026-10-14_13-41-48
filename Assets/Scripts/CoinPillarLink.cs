using UnityEngine;

public class CoinPillarLink : MonoBehaviour
{
    [Tooltip("Pillar(s) that turn off when this coin is collected")]
    public GameObject[] pillars;

    bool quitting;
    void OnApplicationQuit() => quitting = true;

    // Runs when the coin is hidden OR destroyed by your collect script
    void OnDisable()
    {
        // Ignore when stopping Play mode or changing scenes
        if (quitting || !gameObject.scene.isLoaded) return;

        foreach (GameObject p in pillars)
        {
            if (p == null) continue;

            PillarSink sink = p.GetComponent<PillarSink>();
            if (sink != null) sink.Sink();   // animated (optional)
            else p.SetActive(false);         // instant
        }
    }
}